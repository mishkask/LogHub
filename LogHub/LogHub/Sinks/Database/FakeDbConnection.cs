using System.Globalization;

namespace LogHub.Sinks.Database;

/// <summary>Заглушка клиента БД: настоящая база в задании не используется.</summary>
internal sealed class FakeDbConnection(string connectionString)
{
    private bool _open;

    public void Open()
    {
        _open = true;
        Console.WriteLine($"[БД] соединение открыто: {connectionString}");
    }

    public void Execute(string sql, DateTime date, string severity, string text)
    {
        if (!_open)
        {
            throw new InvalidOperationException("Соединение не открыто");
        }

        Console.WriteLine(string.Create(
            CultureInfo.InvariantCulture, $"[БД] {sql} -> {date:O}, {severity}, {text}"));
    }

    public void Close()
    {
        _open = false;
        Console.WriteLine("[БД] соединение закрыто");
    }
}
