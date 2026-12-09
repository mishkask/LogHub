using System.Globalization;
using LogHub.Core;

namespace LogHub.Formatting;

public sealed class CsvFormatter : ILogFormatter
{
    public string Format(LogRecord record) => string.Create(
        CultureInfo.InvariantCulture,
        $"{record.Date:O};{record.Severity};{record.Message}");
}
