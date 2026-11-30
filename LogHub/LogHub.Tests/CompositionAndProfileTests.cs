using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Processing;
using LogHub.Reading;
using LogHub.Sinks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class CompositionAndProfileTests
{
    private static readonly Dictionary<string, string> Settings = new()
    {
        ["sink"] = "memory",
        ["format"] = "unknown",
        ["minSeverity"] = "Warning",
    };

    private static readonly string[] ExpectedTexts = ["сбой"];

    [TestMethod]
    public void ContainerBuildsApplicationWithReplacedDependencies()
    {
        var sink = new RecordingSink();
        var services = new ServiceCollection().AddLogHub(Settings, "не читается");
        services.AddSingleton<ISinkFactory>(new StubSinkFactory("memory", sink));
        services.AddSingleton<ILineSource>(new ListLineSource(
            "2026-01-15T10:00:00|Info|старт", "2026-01-15T10:00:01|Error|сбой"));

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
        var result = provider.GetRequiredService<LogHubApplication>().Run();

        Assert.AreEqual(new ProcessingResult(1, 1), result);
        CollectionAssert.AreEqual(ExpectedTexts, sink.Texts);
    }

    [TestMethod]
    [DataRow("console", "console")]
    [DataRow("file", "file")]
    public void ProfileNameSelectsSink(string profile, string expectedSink)
    {
        var profiles = new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["console"] = new Dictionary<string, string> { ["sink"] = "console" },
            ["file"] = new Dictionary<string, string> { ["sink"] = "file" },
        };

        var settings = ProfileResolver.Resolve(
            new Dictionary<string, string> { ["profile"] = profile }, name => profiles[name]);

        Assert.AreEqual(expectedSink, settings["sink"]);
    }

    [TestMethod]
    public void MainFileOverridesProfile()
    {
        var settings = ProfileResolver.Resolve(
            new Dictionary<string, string> { ["profile"] = "any", ["format"] = "csv" },
            _ => new Dictionary<string, string> { ["format"] = "plain", ["sink"] = "file" });

        Assert.AreEqual("csv", settings["format"]);
        Assert.AreEqual("file", settings["sink"]);
    }
}
