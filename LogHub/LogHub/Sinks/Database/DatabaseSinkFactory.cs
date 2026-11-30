namespace LogHub.Sinks.Database;

public sealed class DatabaseSinkFactory : ISinkFactory
{
    public string Name => "database";

    public ILogSink Open(IReadOnlyDictionary<string, string> settings) =>
        new DatabaseSink(new FakeDbConnection(settings.GetValueOrDefault("connection", "local")));
}
