using System.Text.Json;
using LogHub.Adapters;
using LogHub.Adapters.External;
using LogHub.Composition.Sinks;
using LogHub.Configuration;
using LogHub.Core;
using LogHub.Decorators;
using LogHub.Filtering;
using LogHub.Proxies;
using LogHub.Rules;
using LogHub.Sinks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class StructuralPatternTests
{
    private static readonly DateTime Moment = new(2026, 1, 15, 10, 0, 0);

    private static LogRecord Record(string severity = "Error", string message = "сбой") => new(Moment, severity, message);

    private static void WriteThree(ILogSink sink)
    {
        for (var i = 1; i <= 3; i++)
        {
            sink.Write(Record(message: $"r{i}"), $"r{i}");
        }
    }

    // ---------- Адаптер ----------

    [TestMethod]
    public void ObjectAdapterConvertsCallForSqlStyleSink()
    {
        var external = new ExternalSqlLog();

        new SqlSinkAdapter(external).Write(Record("Warning"), "текст");

        Assert.AreEqual(new SqlRow(Moment, 2, "текст"), external.Rows.Single());
    }

    [TestMethod]
    public void ClassAdapterConvertsCallForSqlStyleSink()
    {
        var adapter = new SqlSinkClassAdapter();

        adapter.Write(Record("Critical"), "текст");

        Assert.AreEqual(new SqlRow(Moment, 4, "текст"), adapter.Rows.Single());
    }

    [TestMethod]
    public void ObjectAdapterConvertsCallForDocumentSink()
    {
        var external = new ExternalDocumentStore();

        new DocumentSinkAdapter(external).Write(Record(), "текст");

        AssertDocument(external.Documents.Single());
    }

    [TestMethod]
    public void ClassAdapterConvertsCallForDocumentSink()
    {
        var adapter = new DocumentSinkClassAdapter();

        adapter.Write(Record(), "текст");

        AssertDocument(adapter.Documents.Single());
    }

    private static void AssertDocument(string json)
    {
        using var document = JsonDocument.Parse(json);

        Assert.AreEqual("Error", document.RootElement.GetProperty("severity").GetString());
        Assert.AreEqual("текст", document.RootElement.GetProperty("message").GetString());
    }

    [TestMethod]
    public void BothAdapterKindsAreUsedThroughTheSameInterface()
    {
        var objectAdapter = new SqlSinkAdapter(new ExternalSqlLog());
        var classAdapter = new SqlSinkClassAdapter();

        foreach (ILogSink sink in new ILogSink[] { objectAdapter, classAdapter })
        {
            sink.Write(Record(), "x");
        }

        Assert.AreEqual(1, classAdapter.Rows.Count);
    }

    // ---------- Декоратор ----------

    [TestMethod]
    public void TimingDecoratorMeasuresEachWrite()
    {
        var measured = new List<TimeSpan>();
        var sink = new TimingSink(new FlakySink(0), new TickClock(), measured.Add);

        WriteThree(sink);

        Assert.AreEqual(3, measured.Count);
        Assert.IsTrue(measured.All(time => time > TimeSpan.Zero));
    }

    [TestMethod]
    public void RetryDecoratorRepeatsAfterFailure()
    {
        var inner = new FlakySink(failures: 2);

        new RetrySink(inner, attempts: 3).Write(Record(), "a");

        Assert.AreEqual(3, inner.Calls);
        Assert.AreEqual(1, inner.Delivered.Count);
    }

    [TestMethod]
    public void RetryDecoratorGivesUpAfterTheLastAttempt()
    {
        var inner = new FlakySink(failures: 5);

        Assert.ThrowsExactly<IOException>(() => new RetrySink(inner, attempts: 3).Write(Record(), "a"));
        Assert.AreEqual(3, inner.Calls);
    }

    [TestMethod]
    public void BufferingDecoratorFlushesRemainderOnDispose()
    {
        var inner = new FlakySink(0);
        var buffer = new BufferingSink(inner, size: 5);

        WriteThree(buffer);
        Assert.AreEqual(0, inner.Delivered.Count);
        buffer.Dispose();

        Assert.AreEqual(3, inner.Delivered.Count);
        Assert.AreEqual(0, buffer.Pending);
    }

    [TestMethod]
    public void BufferingDecoratorPassesFullBatchesOnTheWay()
    {
        var inner = new FlakySink(0);
        var buffer = new BufferingSink(inner, size: 2);

        WriteThree(buffer);

        Assert.AreEqual(2, inner.Delivered.Count);
        Assert.AreEqual(1, buffer.Pending);
    }

    [TestMethod]
    public void OrderOfTimingAndRetryChangesWhatIsMeasured()
    {
        var outerMeasures = 0;
        var innerMeasures = 0;

        // Время вокруг повтора: одна запись — один замер, сколько бы попыток ни было.
        var timingOutside = new TimingSink(
            new RetrySink(new FlakySink(1), 2), new TickClock(), _ => outerMeasures++);
        // Время внутри повтора: каждая попытка измеряется отдельно.
        var timingInside = new RetrySink(
            new TimingSink(new FlakySink(1), new TickClock(), _ => innerMeasures++), 2);

        timingOutside.Write(Record(), "a");
        timingInside.Write(Record(), "a");

        Assert.AreEqual((1, 2), (outerMeasures, innerMeasures));
    }

    [TestMethod]
    public void OrderOfTimingAndBufferingChangesWhatIsMeasured()
    {
        var outer = 0;
        var inner = 0;
        var timingOutside = new TimingSink(
            new BufferingSink(new FlakySink(0), 2), new TickClock(), _ => outer++);
        var timingInside = new BufferingSink(
            new TimingSink(new FlakySink(0), new TickClock(), _ => inner++), 2);

        WriteThree(timingOutside);
        WriteThree(timingInside);

        // Снаружи замеряется каждый вызов Write, внутри — только реальная запись после сброса буфера.
        Assert.AreEqual((3, 2), (outer, inner));
    }

    [TestMethod]
    public void DecoratorsStackAndDisposeReleasesTheWholeStack()
    {
        var inner = new FlakySink(failures: 1);
        var stack = new BufferingSink(new RetrySink(new TimingSink(inner, new TickClock(), _ => { }), 2), 10);

        WriteThree(stack);
        stack.Dispose();

        Assert.AreEqual(3, inner.Delivered.Count);
        Assert.AreEqual(4, inner.Calls);
    }

    // ---------- Заместитель ----------

    [TestMethod]
    public void VirtualProxyDoesNotOpenConnectionBeforeFirstWrite()
    {
        var opened = 0;
        var proxy = new LazySinkProxy(() =>
        {
            opened++;
            return new FlakySink(0);
        });

        Assert.AreEqual(0, opened);
        Assert.IsFalse(proxy.IsOpened);

        proxy.Write(Record(), "a");
        proxy.Write(Record(), "b");

        Assert.AreEqual(1, opened);
        Assert.IsTrue(proxy.IsOpened);
    }

    [TestMethod]
    public void DatabaseSinkIsOpenedLazilyByTheFactory()
    {
        var sink = new DatabaseSinkFactory().Open(
            new ConfigService(new Dictionary<string, string> { ["connection"] = "local" }));

        Assert.IsFalse(((LazySinkProxy)sink).IsOpened);
    }

    [TestMethod]
    public void CachingProxyAsksTheSourceOncePerKey()
    {
        var source = new CountingReference();
        var proxy = new CachingReferenceProxy(source);

        var first = proxy.Lookup("Error");
        var second = proxy.Lookup("Error");
        proxy.Lookup("Info");

        Assert.AreEqual(first, second);
        Assert.AreEqual(2, source.Calls);
    }

    // ---------- Компоновщик ----------

    [TestMethod]
    [DataRow("Error", "обычное", true)]
    [DataRow("Error", "healthcheck ok", false)]
    [DataRow("Info", "обычное", false)]
    public void AndNotRuleCountsCorrectly(string severity, string message, bool expected)
    {
        var rule = new AndRule(new SeverityAtLeast("Warning"), new NotRule(new MessageContains("healthcheck")));

        Assert.AreEqual(expected, rule.Matches(Record(severity, message)));
    }

    [TestMethod]
    [DataRow("Debug", "ничего", false)]
    [DataRow("Debug", "авария", true)]
    [DataRow("Critical", "ничего", true)]
    public void OrRuleCountsCorrectly(string severity, string message, bool expected)
    {
        var rule = new OrRule(new SeverityAtLeast("Critical"), new MessageContains("авария"));

        Assert.AreEqual(expected, rule.Matches(Record(severity, message)));
    }

    [TestMethod]
    public void EmptyCompositesFollowLogic()
    {
        Assert.IsTrue(new AndRule().Matches(Record()));
        Assert.IsFalse(new OrRule().Matches(Record()));
    }

    [TestMethod]
    public void ClientTreatsLeafAndCompositeTheSame()
    {
        ILogRule leaf = new SeverityAtLeast("Error");
        ILogRule composite = new OrRule(leaf, new MessageContains("x"));
        var records = new[] { Record("Info"), Record("Error"), Record("Critical", "x") };

        Assert.AreEqual(2, CountMatches(leaf, records));
        Assert.AreEqual(2, CountMatches(composite, records));
    }

    private static int CountMatches(ILogRule rule, IEnumerable<LogRecord> records) => records.Count(rule.Matches);

    [TestMethod]
    public void RuleWorksAsALinkOfTheFilterChain()
    {
        var chain = new FilterChain([new RuleFilter(new NotRule(new MessageContains("healthcheck")))]);

        Assert.IsTrue(chain.Accepts(Record(message: "сбой")));
        Assert.IsFalse(chain.Accepts(Record(message: "Healthcheck")));
    }

    private sealed class TickClock : TimeProvider
    {
        private long _now;

        public override long TimestampFrequency => 1000;

        public override long GetTimestamp() => _now += 10;
    }

    private sealed class FlakySink(int failures) : ILogSink
    {
        private int _failuresLeft = failures;

        public int Calls { get; private set; }

        public List<string> Delivered { get; } = [];

        public void Write(LogRecord record, string text)
        {
            Calls++;

            if (_failuresLeft > 0)
            {
                _failuresLeft--;
                throw new IOException("сбой записи");
            }

            Delivered.Add(text);
        }
    }

    private sealed class CountingReference : IReferenceData
    {
        public int Calls { get; private set; }

        public string Lookup(string key)
        {
            Calls++;
            return $"описание {key}";
        }
    }
}
