namespace LogHub.Sinks.ConsoleOutput;

public sealed class ConsoleSinkFactory : ISinkFactory
{
    public string Name => "console";

    public ILogSink Open(IReadOnlyDictionary<string, string> settings) => new ConsoleSink();
}
