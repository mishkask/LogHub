using System.Globalization;
using LogHub.Core;

namespace LogHub.Parsing;

/// <summary>Формат «дата|уровень|сообщение».</summary>
public static class PipeLogParser
{
    /// <returns>null, если строка не соответствует формату.</returns>
    public static LogRecord? Parse(string line)
    {
        var parts = line.Split('|', 3);

        return parts.Length == 3 &&
               DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? new LogRecord(date, parts[1].Trim(), parts[2].Trim())
            : null;
    }
}
