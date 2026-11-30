using LogHub.Core;

namespace LogHub.Sinks.Database;

internal sealed class DatabaseSink : ILogSink, IDisposable
{
    private const string Insert = "INSERT INTO logs(date, severity, message) VALUES(@d, @s, @m)";

    private readonly FakeDbConnection _connection;

    public DatabaseSink(FakeDbConnection connection)
    {
        _connection = connection;
        _connection.Open();
    }

    public void Write(LogRecord record, string text) =>
        _connection.Execute(Insert, record.Date, record.Severity, text);

    public void Dispose() => _connection.Close();
}
