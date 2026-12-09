using LogHub.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class FacadeTests
{
    [TestMethod]
    public void FacadeWorksOnDefaultConfiguration()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(path, [
                "2026-01-15T10:00:00|Debug|отладка",
                "2026-01-15T10:00:01|Info|старт",
                "2026-01-15T10:00:02|Error|сбой"]);
            using var console = new ConsoleCapture();

            var result = LogHubSystem.Run(LogHubSystem.DefaultConfig, path);

            Assert.AreEqual((2, 1), (result.Written, result.Skipped));
            StringAssert.Contains(console.Text, "[Error] сбой");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void FacadeLetsConfigOverrideDefaults()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(path, ["2026-01-15T10:00:01|Info|старт", "2026-01-15T10:00:02|Error|сбой"]);
            using var console = new ConsoleCapture();

            var result = LogHubSystem.Run(new Dictionary<string, string> { ["minSeverity"] = "Error" }, path);

            Assert.AreEqual((1, 1), (result.Written, result.Skipped));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void EntryPointPrintsSummaryAndUsage()
    {
        var output = new StringWriter();
        var errors = new StringWriter();

        Assert.AreEqual(1, LogHubSystem.Run([], output, errors));
        StringAssert.Contains(errors.ToString(), "Использование");
        Assert.AreEqual(0, LogHubSystem.Run(["--graph"], output, errors));
        StringAssert.Contains(output.ToString(), "Цикл");
    }

    [TestMethod]
    public void ClientProgramIsShortAndUsesNoInternalNamespaces()
    {
        var code = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "ClientSource", "Program.cs"))
            .Where(line => !string.IsNullOrWhiteSpace(line) && !line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            .ToList();

        Assert.IsTrue(code.Count <= 5, $"Клиент занимает {code.Count} строк");
        Assert.IsFalse(code.Any(line => line.TrimStart().StartsWith("using ", StringComparison.Ordinal)));
    }
}
