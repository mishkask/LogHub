using LogHub.Configuration;
using LogHub.Sinks;
using LogHub.Sinks.ConsoleOutput;

namespace LogHub.Composition.Sinks;

public sealed class ConsoleSinkFactory : ISinkFactory
{
    public string Name => "console";

    public ILogSink Open(IConfigService config) => new ConsoleSink();
}
