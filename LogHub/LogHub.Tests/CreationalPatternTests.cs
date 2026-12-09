using LogHub.Building;
using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Core;
using LogHub.Families;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Processing;
using LogHub.Prototypes;
using LogHub.Rules;
using LogHub.Sinks.ConsoleOutput;
using LogHub.Sinks.TextFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class CreationalPatternTests
{
    private static readonly string[] Lines =
    [
        "2026-01-15T10:00:00|Debug|отладка",
        "2026-01-15T10:00:01|Warning|healthcheck ok",
        "2026-01-15T10:00:02|Error|сбой",
        "2026-01-15T10:00:03|Info|старт",
    ];

    private static readonly string[] SeverityAndDuplicates = ["severity", "duplicates"];
    private static readonly string[] SeverityOnly = ["severity"];
    private static readonly string[] ExpectedBuilt = ["сбой"];

    private static readonly LogRecord Sample = new(new DateTime(2026, 1, 15, 10, 0, 0), "Error", "сбой");

    // ---------- Фабричный метод ----------

    [TestMethod]
    [DataRow("pipe", typeof(PipeTextImporter))]
    [DataRow("stacktrace", typeof(StackTraceImporter))]
    [DataRow("memory", typeof(InMemoryImporter))]
    public void FactoryMethodReturnsImporterForConfiguredSource(string source, Type expected)
    {
        var factories = CompositionRoot.Discover(typeof(IImporterFactory))
            .Select(type => (IImporterFactory)Activator.CreateInstance(type)!);
        var config = new ConfigService(new Dictionary<string, string>
        {
            ["source"] = source,
            ["input"] = "не читается",
            ["memory"] = "",
        });

        Assert.IsInstanceOfType(new ImporterCatalog(factories).Create(config), expected);
    }

    // ---------- Абстрактная фабрика ----------

    [TestMethod]
    public void DevelopmentFamilyGivesConsoleMemoryAndPlainFormat()
    {
        var system = LogSystem.From(new DevelopmentFactory());

        Assert.IsInstanceOfType<ConsoleSink>(system.Output.Sink);
        Assert.IsInstanceOfType<InMemoryRecordStore>(system.Storage.Store);
        Assert.IsInstanceOfType<PlainFormatter>(system.Format.Formatter);
    }

    [TestMethod]
    public void ProductionFamilyGivesFileDatabaseAndCompactFormat()
    {
        using var file = new StringWriter();
        var system = LogSystem.From(new ProductionFactory(file, "prod"));

        Assert.IsInstanceOfType<FileSink>(system.Output.Sink);
        Assert.IsInstanceOfType<DatabaseRecordStore>(system.Storage.Store);
        Assert.IsInstanceOfType<JsonLinesFormatter>(system.Format.Formatter);
    }

    [TestMethod]
    public void DevelopmentFamilyComponentsWorkTogether()
    {
        using var console = new ConsoleCapture();
        var system = LogSystem.From(new DevelopmentFactory());

        system.Write(Sample);

        StringAssert.Contains(console.Text, "[Error] сбой");
        Assert.AreEqual(1, system.Storage.Store.Count);
    }

    [TestMethod]
    public void ProductionFamilyComponentsWorkTogether()
    {
        using var console = new ConsoleCapture();
        var file = new StringWriter();
        var system = LogSystem.From(new ProductionFactory(file, "prod"));

        system.Write(Sample);

        StringAssert.Contains(file.ToString(), "\"message\":\"сбой\"");
        Assert.AreEqual(1, system.Storage.Store.Count);
        (system.Storage.Store as IDisposable)?.Dispose();
    }

    [TestMethod]
    public void PartsOfDifferentFamiliesCannotBeMixed()
    {
        // Смешивание запрещено типами: конструктор принимает только части своего семейства,
        // поэтому строка с чужой частью не компилируется.
        var constructor = typeof(LogSystem<IDevelopmentFamily>).GetConstructors().Single();
        var output = constructor.GetParameters()[0].ParameterType;

        Assert.IsTrue(output.IsAssignableFrom(typeof(OutputPart<IDevelopmentFamily>)));
        Assert.IsFalse(output.IsAssignableFrom(typeof(OutputPart<IProductionFamily>)));
    }

    // ---------- Строитель ----------

    [TestMethod]
    public void BuilderWithoutSourceExplainsWhatIsMissing()
    {
        var error = Assert.ThrowsExactly<InvalidOperationException>(
            () => new PipelineBuilder().WriteTo(new RecordingSink()).Build());

        StringAssert.Contains(error.Message, "источник");
    }

    [TestMethod]
    public void BuilderWithoutSinkExplainsWhatIsMissing()
    {
        var error = Assert.ThrowsExactly<InvalidOperationException>(
            () => new PipelineBuilder().FromImporter(new InMemoryImporter(Lines)).Build());

        StringAssert.Contains(error.Message, "приёмник");
    }

    [TestMethod]
    public void ClassicAndFluentBuildersGiveTheSameResult()
    {
        var fluentSink = new RecordingSink();
        var classicSink = new RecordingSink();

        var fluent = new PipelineBuilder()
            .FromImporter(new InMemoryImporter(Lines))
            .FilterBySeverity("Error")
            .WriteTo(fluentSink)
            .Build()
            .Run();
        var classic = new PipelineDirector(new StandardPipelineBuilder())
            .Build(new InMemoryImporter(Lines), classicSink, "Error")
            .Run();

        Assert.AreEqual(fluent, classic);
        CollectionAssert.AreEqual(fluentSink.Texts, classicSink.Texts);
        Assert.AreEqual(1, classicSink.Texts.Count);
    }

    [TestMethod]
    public void FluentBuilderAcceptsCompositeRules()
    {
        var sink = new RecordingSink();

        new PipelineBuilder()
            .FromImporter(new InMemoryImporter(Lines))
            .FilterBy(new AndRule(new SeverityAtLeast("Warning"), new NotRule(new MessageContains("healthcheck"))))
            .FormatWith(new MessageOnlyFormatter())
            .WriteTo(sink)
            .Build()
            .Run();

        CollectionAssert.AreEqual(ExpectedBuilt, sink.Texts);
    }

    [TestMethod]
    public void BuilderReadsPipeFileFromDisk()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(path, Lines);
            var sink = new RecordingSink();

            var result = new PipelineBuilder().FromFile(path).WriteTo(sink).Build().Run();

            Assert.AreEqual(new ProcessingResult(4, 0), result);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // ---------- Прототип ----------

    private static ProfileTemplate Base() => new(
        "base", new SinkSettings("console", new Dictionary<string, string> { ["format"] = "plain" }), ["severity"]);

    [TestMethod]
    public void ShallowCopySharesNestedObjectsSoCloneMutationBreaksOriginal()
    {
        var original = Base();
        var copy = original.ShallowCopy();

        copy.Filters.Add("duplicates");
        copy.Sink.Options["format"] = "json";

        Assert.AreSame(original.Filters, copy.Filters);
        CollectionAssert.AreEqual(SeverityAndDuplicates, original.Filters);
        Assert.AreEqual("json", original.Sink.Options["format"]);
    }

    [TestMethod]
    public void DeepCopyKeepsOriginalIntact()
    {
        var original = Base();
        var copy = original.Clone();

        copy.Filters.Add("duplicates");
        copy.Sink.Options["format"] = "json";
        copy.Sink.Name = "file";

        Assert.AreNotSame(original.Filters, copy.Filters);
        CollectionAssert.AreEqual(SeverityOnly, original.Filters);
        Assert.AreEqual("plain", original.Sink.Options["format"]);
        Assert.AreEqual("console", original.Sink.Name);
    }

    [TestMethod]
    public void TemplateRegistryHandsOutIndependentCopies()
    {
        var templates = ProfileTemplates.Standard();

        var first = templates.Create("file");
        first.Filters.Clear();
        first.Sink.Options["minSeverity"] = "Debug";
        var second = templates.Create("file");

        CollectionAssert.AreEqual(SeverityAndDuplicates, second.Filters);
        Assert.AreEqual("Warning", second.Sink.Options["minSeverity"]);
        Assert.ThrowsExactly<KeyNotFoundException>(() => templates.Create("нет такого"));
    }

    [TestMethod]
    public void TemplateConvertsToSettings()
    {
        var settings = ProfileTemplates.Standard().Create("file").ToSettings();

        Assert.AreEqual("file", settings["sink"]);
        Assert.AreEqual("severity,duplicates", settings["filters"]);
        Assert.AreEqual("jsonl", settings["format"]);
    }
}

internal sealed class ConsoleCapture : IDisposable
{
    private readonly TextWriter _previous = Console.Out;
    private readonly StringWriter _writer = new();

    public ConsoleCapture() => Console.SetOut(_writer);

    public string Text => _writer.ToString();

    public void Dispose()
    {
        Console.SetOut(_previous);
        _writer.Dispose();
    }
}
