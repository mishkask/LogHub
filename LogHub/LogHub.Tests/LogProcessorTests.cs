using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Processing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class LogProcessorTests
{
    private static readonly string[] ExpectedTexts = ["старт", "сбой"];

    [TestMethod]
    public void WritesAcceptedRecordsAndCountsSkipped()
    {
        var sink = new RecordingSink();
        var processor = new LogProcessor(
            new FilterChain([new MinSeverityFilter(new FilterOptions("Info"))]), new MessageOnlyFormatter(), sink);

        var result = processor.Process(new InMemoryImporter([
            "2026-01-15T10:00:00|Debug|отладка",
            "2026-01-15T10:00:01|Info|старт",
            "мусор",
            "2026-01-15T10:00:02|Error|сбой"]));

        Assert.AreEqual(new ProcessingResult(Written: 2, Skipped: 2), result);
        CollectionAssert.AreEqual(ExpectedTexts, sink.Texts);
    }

    [TestMethod]
    [DataRow("Debug", false)]
    [DataRow("Info", false)]
    [DataRow("Warning", true)]
    [DataRow("Critical", true)]
    [DataRow("Verbose", false)]
    public void FilterComparesSeverityRank(string severity, bool expected)
    {
        var record = new Core.LogRecord(default, severity, "x");

        Assert.AreEqual(expected, new MinSeverityFilter(new FilterOptions("Warning")).Accepts(record));
    }
}
