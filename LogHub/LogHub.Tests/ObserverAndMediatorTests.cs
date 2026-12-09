using LogHub.Composition;
using LogHub.Core;
using LogHub.Entries;
using LogHub.Events;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Mediation;
using LogHub.Processing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class ObserverAndMediatorTests
{
    private static readonly string[] ExpectedTexts = ["r0", "r1", "r2", "r3", "r4"];
    private static readonly DateTime Moment = new(2026, 1, 15, 10, 0, 0);

    private static LogRecord Record(string severity, string message = "x") => new(Moment, severity, message);

    [TestMethod]
    public void UnsubscribedObserverGetsNoMoreEvents()
    {
        var events = new PipelineEvents();
        var counter = new CountingObserver();
        var subscription = events.Subscribe(counter);

        events.Publish(Record("Info"), "a");
        subscription.Dispose();
        events.Publish(Record("Info"), "b");

        Assert.AreEqual(1, counter.Count);
    }

    [TestMethod]
    public void FailingObserverDoesNotStopTheOthers()
    {
        var events = new PipelineEvents();
        var before = new CountingObserver();
        var after = new CountingObserver();
        events.Subscribe(before);
        events.Subscribe(new ThrowingObserver());
        events.Subscribe(after);

        events.Publish(Record("Info"), "a");

        Assert.AreEqual((1, 1), (before.Count, after.Count));
        Assert.AreEqual(1, events.Failures.Count);
        Assert.IsInstanceOfType<InvalidOperationException>(events.Failures[0].Error);
    }

    [TestMethod]
    public void FailingPullObserverDoesNotStopTheOthers()
    {
        var events = new PipelineEvents();
        var counter = new PullCountingObserver();
        events.Subscribe(new ThrowingPull());
        events.Subscribe(counter);

        events.Publish(Record("Info"), "a");

        Assert.AreEqual(1, counter.Count);
    }

    [TestMethod]
    public void PushAndPullGiveTheSameResultOnTheSameData()
    {
        var pushOutput = new StringWriter();
        var pullOutput = new StringWriter();
        var events = new PipelineEvents();
        var pushCounter = new CountingObserver();
        var pullCounter = new PullCountingObserver();
        events.Subscribe(pushCounter);
        events.Subscribe(pullCounter);
        events.Subscribe(new CriticalAlertObserver(pushOutput));
        events.Subscribe(new PullCriticalAlertObserver(pullOutput));

        foreach (var severity in new[] { "Info", "Critical", "Error", "Critical" })
        {
            events.Publish(Record(severity, severity), severity);
        }

        Assert.AreEqual(pushCounter.Count, pullCounter.Count);
        Assert.AreEqual(pushOutput.ToString(), pullOutput.ToString());
        Assert.AreEqual(4, pullCounter.Count);
    }

    [TestMethod]
    public void CriticalAlertReactsOnlyToCriticalRecords()
    {
        var output = new StringWriter();
        var alert = new CriticalAlertObserver(output);

        alert.OnProcessed(new RecordProcessed(Record("Error", "e"), "e"));
        alert.OnProcessed(new RecordProcessed(Record("Critical", "c"), "c"));

        Assert.AreEqual(1, alert.Alerts);
        StringAssert.Contains(output.ToString(), "ALERT: c");
    }

    [TestMethod]
    public void StatisticsObserverAppliesAVisitorToEachRecord()
    {
        var statistics = new StatisticsObserver();

        statistics.OnProcessed(new RecordProcessed(Record("Info", "a=1"), ""));
        statistics.OnProcessed(new RecordProcessed(Record("Info", "обычная"), ""));

        Assert.AreEqual((1, 0, 1), (statistics.Statistics.Simple, statistics.Statistics.Exceptions, statistics.Statistics.Metrics));
    }

    [TestMethod]
    public void ObserverSetupSubscribesNamedObservers()
    {
        var output = new StringWriter();
        var events = ObserverSetup.Create("counter, console", output, TextWriter.Null);

        events.Publish(Record("Info"), "строка");

        StringAssert.Contains(output.ToString(), "> строка");
        Assert.ThrowsExactly<NotSupportedException>(() => ObserverSetup.Create("magic", output, output));
    }

    [TestMethod]
    public void OverloadedPipelinePausesImporterThroughMediatorOnly()
    {
        var mediator = new PipelineMediator();
        var monitor = new LoadMonitor(mediator, limit: 2);
        var importer = new ThrottledImporter(Importer(5), mediator);
        var sink = new RecordingSink();
        var processor = new LogProcessor(
            new FilterChain([]), new MessageOnlyFormatter(), sink, monitor: monitor);

        var result = processor.Process(importer);

        Assert.AreEqual(new ProcessingResult(5, 0), result);
        CollectionAssert.AreEqual(ExpectedTexts, sink.Texts);
    }

    [TestMethod]
    public void ImporterIsPausedAfterTheLimitUntilRelieved()
    {
        var mediator = new PipelineMediator();
        var monitor = new LoadMonitor(mediator, limit: 2);
        var importer = new ThrottledImporter(Importer(5), mediator);

        var firstBatch = importer.Import().Select(item =>
        {
            monitor.Count();
            return item;
        }).ToList();
        var pausedBatch = importer.Import().Count();
        monitor.Relieve();
        var resumed = importer.Import().Count();

        Assert.AreEqual((2, 0, 3), (firstBatch.Count, pausedBatch, resumed));
    }

    [TestMethod]
    public void MediatorDoesNotEchoSignalToItsSender()
    {
        var mediator = new PipelineMediator();
        var first = new SignalLog();
        var second = new SignalLog();
        mediator.Register(first);
        mediator.Register(second);

        mediator.Notify(first, PipelineSignal.Overloaded);

        Assert.AreEqual(0, first.Signals.Count);
        CollectionAssert.AreEqual(new[] { PipelineSignal.Overloaded }, second.Signals);
    }

    [TestMethod]
    public void EventsAreRaisedForWrittenRecordsOnly()
    {
        var events = new PipelineEvents();
        var counter = new CountingObserver();
        events.Subscribe(counter);
        var processor = new LogProcessor(
            new FilterChain([new MinSeverityFilter(new FilterOptions("Error"))]),
            new MessageOnlyFormatter(), new RecordingSink(), events);

        processor.Process(new InMemoryImporter([
            "2026-01-15T10:00:00|Info|a", "2026-01-15T10:00:01|Error|b", "2026-01-15T10:00:02|Critical|c"]));

        Assert.AreEqual(2, counter.Count);
        Assert.AreEqual("c", events.Last?.Message);
    }

    private static InMemoryImporter Importer(int count) =>
        new(Enumerable.Range(0, count).Select(i => $"2026-01-15T10:00:0{i}|Info|r{i}").ToList());

    private sealed class ThrowingObserver : IPushObserver
    {
        public void OnProcessed(RecordProcessed notification) => throw new InvalidOperationException("сбой подписчика");
    }

    private sealed class ThrowingPull : IPullObserver
    {
        public void OnChanged(IProcessingState state) => throw new InvalidOperationException("сбой подписчика");
    }

    private sealed class SignalLog : IColleague
    {
        public List<PipelineSignal> Signals { get; } = [];

        public void Receive(PipelineSignal signal) => Signals.Add(signal);
    }
}
