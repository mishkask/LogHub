using LogHub.Configuration;
using LogHub.Sinks;
using LogHub.Sinks.Database;

namespace LogHub.Composition.Sinks;

public sealed class DatabaseSinkFactory : ISinkFactory
{
    public string Name => "database";

    public ILogSink Open(IConfigService config) =>
        new DatabaseSink(new FakeDbConnection(config.GetValue("connection")));
}
