using LogHub.Core;
using LogHub.Entries;
using LogHub.Formatting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class VisitorTests
{
    private static readonly string[] ExpectedCalls = ["Simple", "Exception", "Metric"];
    private static readonly DateTime Moment = new(2026, 1, 15, 10, 0, 0);

    private static LogRecord Record(string message) => new(Moment, "Error", message);

    private static LogEntry[] Entries() =>
    [
        LogEntryClassifier.Classify(Record("просто")),
        LogEntryClassifier.Classify(Record("сбой\n   at A.B() in a.cs:1\n   at C.D() in c.cs:2")),
        LogEntryClassifier.Classify(Record("cpu.load=0.75")),
    ];

    [TestMethod]
    [DataRow("просто", typeof(SimpleLogEntry))]
    [DataRow("сбой\n   at A.B()", typeof(ExceptionLogEntry))]
    [DataRow("cpu.load=12", typeof(MetricLogEntry))]
    [DataRow("a=b", typeof(SimpleLogEntry))]
    public void ClassifierChoosesEntryKind(string message, Type expected)
    {
        Assert.IsInstanceOfType(LogEntryClassifier.Classify(Record(message)), expected);
    }

    [TestMethod]
    public void EachEntryCallsItsOwnVisitOverload()
    {
        var visitor = new CallLogVisitor();

        // Статический тип — LogEntry: выбор перегрузки происходит во втором вызове, внутри Accept.
        foreach (LogEntry entry in Entries())
        {
            entry.Accept(visitor);
        }

        CollectionAssert.AreEqual(ExpectedCalls, visitor.Calls);
    }

    [TestMethod]
    public void TextVisitorFormatsEveryKind()
    {
        var visitor = new TextFormatVisitor();
        var texts = new List<string>();
        foreach (var entry in Entries())
        {
            entry.Accept(visitor);
            texts.Add(visitor.Text);
        }

        Assert.AreEqual("2026-01-15 10:00:00 [Error] просто", texts[0]);
        StringAssert.Contains(texts[1], "   at A.B() in a.cs:1");
        Assert.AreEqual("2026-01-15 10:00:00 [Error] cpu.load=0.75 [метрика cpu.load = 0.75]", texts[2]);
    }

    [TestMethod]
    public void StatisticsVisitorCountsEachKind()
    {
        var visitor = new StatisticsVisitor();
        foreach (var entry in Entries().Concat(Entries().Take(2)))
        {
            entry.Accept(visitor);
        }

        Assert.AreEqual((2, 2, 1), (visitor.Simple, visitor.Exceptions, visitor.Metrics));
    }

    [TestMethod]
    public void ThirdVisitorNeedsNoChangeInEntryClasses()
    {
        // Посетитель определён здесь, в тестах: ни один класс записи для него не менялся.
        var visitor = new SeverityRankVisitor();

        foreach (var entry in Entries())
        {
            entry.Accept(visitor);
        }

        Assert.AreEqual(3 * SeverityScale.Rank("Error"), visitor.Total);
    }

    [TestMethod]
    public void EntryFormatterGivesVisitorTextForAMetric()
    {
        var text = new EntryTextFormatter().Format(Record("cpu.load=3"));

        StringAssert.EndsWith(text, "[метрика cpu.load = 3]");
    }

    private sealed class CallLogVisitor : ILogEntryVisitor
    {
        public List<string> Calls { get; } = [];

        public void Visit(SimpleLogEntry entry) => Calls.Add("Simple");

        public void Visit(ExceptionLogEntry entry) => Calls.Add("Exception");

        public void Visit(MetricLogEntry entry) => Calls.Add("Metric");
    }

    private sealed class SeverityRankVisitor : ILogEntryVisitor
    {
        public int Total { get; private set; }

        public void Visit(SimpleLogEntry entry) => Add(entry);

        public void Visit(ExceptionLogEntry entry) => Add(entry);

        public void Visit(MetricLogEntry entry) => Add(entry);

        private void Add(LogEntry entry) => Total += SeverityScale.Rank(entry.Record.Severity);
    }
}
