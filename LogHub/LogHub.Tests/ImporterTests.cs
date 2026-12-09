using LogHub.Configuration;
using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Processing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Protected;

namespace LogHub.Tests;

[TestClass]
public sealed class ImporterTests
{
    private static readonly string[] ExpectedSteps =
        ["Open", "Read", "Parse a", "Validate", "Parse b", "Validate", "Close", "Release"];

    private static readonly string[] StepsAfterFailure = ["Open", "Read", "Parse a", "Close", "Release"];

    private static StackTraceImporter FromText(string text) => new(() => new StringReader(text));

    private static List<LogRecord> Accepted(ILogImporter importer) =>
        [.. importer.Import().Select(item => item.Record).OfType<LogRecord>()];

    private static (Mock<LogImporterBase> Importer, List<string> Steps) RecordingImporter(bool parseFails = false)
    {
        var steps = new List<string>();
        var mock = new Mock<LogImporterBase> { CallBase = true };
        var calls = mock.Protected();
        calls.Setup("Open").Callback(() => steps.Add("Open"));
        calls.Setup<IEnumerable<string>>("Read").Callback(() => steps.Add("Read")).Returns(["a", "b"]);
        calls.Setup<LogRecord?>("Parse", ItExpr.IsAny<string>())
            .Returns((string raw) =>
            {
                steps.Add("Parse " + raw);
                return parseFails ? throw new FormatException(raw) : new LogRecord(default, "Info", raw);
            });
        calls.Setup<bool>("Validate", ItExpr.IsAny<LogRecord>())
            .Callback(() => steps.Add("Validate")).Returns(true);
        calls.Setup("Close").Callback(() => steps.Add("Close"));
        calls.Setup("Release").Callback(() => steps.Add("Release"));
        return (mock, steps);
    }

    [TestMethod]
    public void TemplateMethodCallsStepsInOrder()
    {
        var (mock, steps) = RecordingImporter();

        _ = mock.Object.Import().ToList();

        CollectionAssert.AreEqual(ExpectedSteps, steps);
    }

    [TestMethod]
    public void TemplateMethodReleasesResourcesWhenStepFails()
    {
        var (mock, steps) = RecordingImporter(parseFails: true);

        Assert.ThrowsExactly<FormatException>(() => mock.Object.Import().ToList());

        CollectionAssert.AreEqual(StepsAfterFailure, steps);
    }

    [TestMethod]
    public void TemplateMethodIsNotVirtual() =>
        Assert.IsFalse(typeof(LogImporterBase).GetMethod(nameof(LogImporterBase.Import))!.IsVirtual &&
                       !typeof(LogImporterBase).GetMethod(nameof(LogImporterBase.Import))!.IsFinal);

    [TestMethod]
    public void ReplacingStrategyChangesResult()
    {
        var sink = new RecordingSink();
        var processor = new LogProcessor(
            new FilterChain([new MinSeverityFilter(new FilterOptions("Debug"))]), new MessageOnlyFormatter(), sink);

        var pipe = processor.Process(new InMemoryImporter(["2026-01-15T10:00:00|Info|один"]));
        var multiline = processor.Process(FromText("2026-01-15 10:00:00 [INFO] два\n2026-01-15 10:00:01 [INFO] три"));

        Assert.AreEqual(new ProcessingResult(1, 0), pipe);
        Assert.AreEqual(new ProcessingResult(2, 0), multiline);
        Assert.AreEqual("один|два|три", string.Join('|', sink.Texts));
    }

    [TestMethod]
    public void DefaultHookKeepsEveryParsedRecord()
    {
        // Пустое сообщение и неизвестный уровень отверг бы переопределённый хук.
        const string line = "2026-01-15T10:00:00|NOTICE|";

        Assert.AreEqual(1, Accepted(new InMemoryImporter([line])).Count);
        Assert.AreEqual(1, Accepted(new PipeTextImporter(() => new StringReader(line))).Count);
    }

    [TestMethod]
    [DataRow("2026-01-15 10:00:00 [NOTICE] неизвестный уровень")]
    [DataRow("2026-01-15 10:00:00 [INFO]")]
    public void OverriddenHookRejectsRecord(string text)
    {
        var item = FromText(text).Import().Single();

        Assert.IsNull(item.Record);
    }

    [TestMethod]
    public void StackTraceLinesAreJoinedIntoOneRecord()
    {
        var records = Accepted(FromText(
            "2026-01-15 10:00:00 [ERROR] сбой\nSystem.IO.IOException: нет места\n   at A.B()\nCaused by: x\n\t... 2 more\n" +
            "2026-01-15 10:00:01 [INFO] дальше"));

        Assert.AreEqual(2, records.Count);
        Assert.AreEqual("сбой\nSystem.IO.IOException: нет места\n   at A.B()\nCaused by: x\n\t... 2 more", records[0].Message);
        Assert.AreEqual("дальше", records[1].Message);
    }

    [TestMethod]
    public void BrokenHeaderDoesNotJoinPreviousRecord()
    {
        var items = FromText("2026-01-15 10:00:00 [INFO] хорошая\n2026-13-45 99:00:00 [ERROR] плохая\n   at A.B()")
            .Import().ToList();

        Assert.AreEqual("хорошая", items[0].Record?.Message);
        Assert.AreEqual(2, items.Count);
        Assert.IsNull(items[1].Record);
    }

    [TestMethod]
    public void OrphanAndForeignLinesAreRejected()
    {
        var items = FromText("   at Orphan()\n2026-01-15 10:00:00 [INFO] запись\nпосторонняя строка").Import().ToList();

        Assert.AreEqual(3, items.Count);
        Assert.AreEqual("запись", items.Single(item => item.Record is not null).Record!.Message);
    }

    [TestMethod]
    public void ImporterCanBeEnumeratedTwice()
    {
        var importer = FromText("2026-01-15 10:00:00 [INFO] запись");

        Assert.AreEqual(1, Accepted(importer).Count);
        Assert.AreEqual(1, Accepted(importer).Count);
    }

    [TestMethod]
    public void UnknownSourceNameIsReported()
    {
        var config = new ConfigService(new Dictionary<string, string> { ["source"] = "xml" });

        Assert.ThrowsExactly<NotSupportedException>(() => new ImporterCatalog([]).Create(config));
    }

    [TestMethod]
    public void JsonLinesEscapesMultilineMessage()
    {
        var record = new LogRecord(new DateTime(2026, 1, 15), "Error", "сбой\n   at C:\\src \"a\"");

        var text = new JsonLinesFormatter().Format(record);

        Assert.IsFalse(text.Contains('\n', StringComparison.Ordinal));
        using var json = System.Text.Json.JsonDocument.Parse(text);
        Assert.AreEqual(record.Message, json.RootElement.GetProperty("message").GetString());
    }
}
