using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using LogHub.Core;

namespace LogHub.Parsing;

/// <summary>Формат «дата|уровень|сообщение».</summary>
public static class PipeLogParser
{
    /// <returns>false, если строка не соответствует формату.</returns>
    public static bool TryParse(string line, [NotNullWhen(true)] out LogRecord? record)
    {
        record = null;
        var parts = line.Split('|', 3);

        if (parts.Length != 3 ||
            !DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return false;
        }

        record = new LogRecord(date, parts[1].Trim(), parts[2].Trim());
        return true;
    }
}
