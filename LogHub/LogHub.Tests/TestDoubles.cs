using LogHub.Configuration;
using LogHub.Core;
using LogHub.Sinks;

namespace LogHub.Tests;

internal sealed class RecordingSink : ILogSink
{
    public List<string> Texts { get; } = [];

    public void Write(LogRecord record, string text) => Texts.Add(text);
}

internal sealed class StubSinkFactory(string name, ILogSink sink) : ISinkFactory
{
    public string Name => name;

    public ILogSink Open(IConfigService config) => sink;
}
