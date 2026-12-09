using System.Globalization;
using LogHub.Core;

namespace LogHub.Formatting;

public sealed class JsonFormatter : ILogFormatter
{
    // Экранируются только кавычки: так вёл себя исходный модуль,
    // а рефакторинг не должен менять поведение.
    public string Format(LogRecord record) =>
        "{\"date\":\"" + record.Date.ToString("O", CultureInfo.InvariantCulture) + "\"," +
        "\"level\":\"" + record.Severity.ToLowerInvariant() + "\"," +
        "\"message\":\"" + record.Message.Replace("\"", "\\\"", StringComparison.Ordinal) + "\"}";
}
