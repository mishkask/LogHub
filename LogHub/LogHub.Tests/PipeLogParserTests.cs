using LogHub.Parsing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class PipeLogParserTests
{
    [TestMethod]
    public void ParsesDateSeverityAndMessage()
    {
        var record = PipeLogParser.Parse("2026-01-15T10:00:02| Error |  Нет файла ");

        Assert.IsNotNull(record);
        Assert.AreEqual(new DateTime(2026, 1, 15, 10, 0, 2), record.Date);
        Assert.AreEqual("Error", record.Severity);
        Assert.AreEqual("Нет файла", record.Message);
    }

    [TestMethod]
    public void KeepsSeparatorInsideMessage() =>
        Assert.AreEqual("a|b|c", PipeLogParser.Parse("2026-01-15T10:00:00|Info|a|b|c")?.Message);

    [TestMethod]
    [DataRow("")]
    [DataRow("строка без разделителей")]
    [DataRow("2026-01-15T10:00:00|только два поля")]
    [DataRow("не дата|Info|сообщение")]
    public void RejectsMalformedLine(string line) => Assert.IsNull(PipeLogParser.Parse(line));
}
