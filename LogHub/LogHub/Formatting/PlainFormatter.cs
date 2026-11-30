using System.Globalization;
using LogHub.Core;

namespace LogHub.Formatting;

public sealed class PlainFormatter : ILogFormatter
{
    public string Format(LogRecord record) => string.Create(
        CultureInfo.InvariantCulture,
        $"{record.Date:yyyy-MM-dd HH:mm:ss} [{record.Severity}] {record.Message}");
}
