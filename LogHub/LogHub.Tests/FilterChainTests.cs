using LogHub.Composition;
using LogHub.Composition.Filters;
using LogHub.Configuration;
using LogHub.Core;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Processing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class FilterChainTests
{
    private static readonly string[] ExpectedTexts = ["раз", "два"];
    private static readonly DateTime Now = new(2026, 3, 1, 12, 0, 0);

    private static LogRecord Record(string severity = "Info", string message = "x", DateTime? date = null) =>
        new(date ?? Now, severity, message);

    private static FilterChain Build(string filters, params IFilterFactory[] extra)
    {
        var config = new ConfigService(new Dictionary<string, string>
        {
            ["filters"] = filters,
            ["minSeverity"] = "Warning",
            ["maxAgeDays"] = "1",
        });
        IFilterFactory[] factories =
        [
            new SeverityFilterFactory(), new AgeFilterFactory(new FixedClock(Now)), new DuplicateFilterFactory(), .. extra,
        ];

        return new FilterChainBuilder(factories, config).Build();
    }

    [TestMethod]
    public void SeverityLinkRejectsLowLevelsOnly()
    {
        var chain = Build("severity");

        Assert.IsFalse(chain.Accepts(Record("Info")));
        Assert.IsTrue(chain.Accepts(Record("Error")));
    }

    [TestMethod]
    public void AgeLinkRejectsOldRecordsOnly()
    {
        var chain = Build("age");

        Assert.IsFalse(chain.Accepts(Record(date: Now.AddDays(-2))));
        Assert.IsTrue(chain.Accepts(Record(date: Now.AddHours(-3))));
    }

    [TestMethod]
    public void DuplicateLinkPassesEachRecordOnce()
    {
        var chain = Build("duplicates");

        Assert.IsTrue(chain.Accepts(Record(message: "a")));
        Assert.IsFalse(chain.Accepts(Record(message: "a")));
        Assert.IsTrue(chain.Accepts(Record(message: "b")));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(" , ")]
    public void EmptyChainPassesEverything(string filters)
    {
        var chain = Build(filters);

        Assert.IsTrue(chain.Accepts(Record("Debug", date: Now.AddYears(-5))));
        Assert.IsTrue(chain.Accepts(Record("Debug", date: Now.AddYears(-5))));
    }

    [TestMethod]
    public void ConfiguredOrderDecidesWhichRecordsReachALink()
    {
        var severityFirst = new ProbeFactory();
        var severityLast = new ProbeFactory();
        var records = new[] { Record("Debug"), Record("Error"), Record("Info") };

        var first = Build("severity,probe", severityFirst);
        var last = Build("probe,severity", severityLast);
        foreach (var record in records)
        {
            first.Accepts(record);
            last.Accepts(record);
        }

        Assert.AreEqual(1, severityFirst.Seen);
        Assert.AreEqual(3, severityLast.Seen);
    }

    [TestMethod]
    public void NewFilterNeedsOnlyANewFactory()
    {
        var chain = Build("severity,probe", new ProbeFactory());

        Assert.IsTrue(chain.Accepts(Record("Error")));
    }

    [TestMethod]
    public void UnknownFilterNameIsReported()
    {
        Assert.ThrowsExactly<NotSupportedException>(() => Build("severity,magic"));
    }

    [TestMethod]
    public void ChainFromSettingsWorksInsideTheWholePipeline()
    {
        var sink = new RecordingSink();
        var settings = new Dictionary<string, string>
        {
            ["sink"] = "memory",
            ["format"] = "unknown",
            ["source"] = "memory",
            ["memory"] = "2026-01-15T10:00:00|Info|раз;2026-01-15T10:00:00|Info|раз;2026-01-15T10:00:01|Info|два",
            ["minSeverity"] = "Debug",
            ["filters"] = "duplicates",
        };
        var services = new ServiceCollection().AddLogHub(settings, "не читается");
        services.AddSingleton<Sinks.ISinkFactory>(new StubSinkFactory("memory", sink));

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
        var result = provider.GetRequiredService<LogHubApplication>().Run();

        Assert.AreEqual(new ProcessingResult(2, 1), result);
        CollectionAssert.AreEqual(ExpectedTexts, sink.Texts);
    }

    private sealed class FixedClock(DateTime now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(now, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private sealed class ProbeFactory : IFilterFactory
    {
        public int Seen { get; private set; }

        public string Name => "probe";

        public FilterHandler Create(IConfigService config) => new Probe(this);

        private sealed class Probe(ProbeFactory owner) : FilterHandler
        {
            protected override bool Check(LogRecord record)
            {
                owner.Seen++;
                return true;
            }
        }
    }
}
