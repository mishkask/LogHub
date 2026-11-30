using LogHub.Configuration;
using LogHub.Core;
using LogHub.Formatting;
using LogHub.Sinks.TextFile;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class FormatterAndConfigTests
{
    private static readonly LogRecord Record =
        new(new DateTime(2026, 1, 15, 10, 0, 2), "Error", "файл \"a\" не найден");

    [TestMethod]
    public void PlainFormatMatchesOriginal() => Assert.AreEqual(
        "2026-01-15 10:00:02 [Error] файл \"a\" не найден", new PlainFormatter().Format(Record));

    [TestMethod]
    public void JsonFormatEscapesQuotes() => Assert.AreEqual(
        "{\"date\":\"2026-01-15T10:00:02.0000000\",\"level\":\"error\",\"message\":\"файл \\\"a\\\" не найден\"}",
        new JsonFormatter().Format(Record));

    [TestMethod]
    public void CsvFormatMatchesOriginal() => Assert.AreEqual(
        "2026-01-15T10:00:02.0000000;Error;файл \"a\" не найден", new CsvFormatter().Format(Record));

    [TestMethod]
    public void ConfigParserSkipsCommentsAndTrims()
    {
        var settings = ConfigParser.Parse(["# комментарий", "", " sink = file ", "без знака равенства"]);

        Assert.AreEqual(1, settings.Count);
        Assert.AreEqual("file", settings["sink"]);
    }

    [TestMethod]
    public void FileSinkWritesLineToWriter()
    {
        using var writer = new StringWriter();
        using var sink = new FileSink(writer);

        sink.Write(Record, "строка");

        Assert.AreEqual("строка" + Environment.NewLine, writer.ToString());
    }
}
