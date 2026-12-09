using System.Globalization;
using System.Text.RegularExpressions;
using LogHub.Core;

namespace LogHub.Entries;

/// <summary>
/// Определяет вид записи по её содержимому: многострочное сообщение — исключение со стектрейсом,
/// «имя=число» — метрика, остальное — простая запись. Это фабрика, а не посетитель.
/// </summary>
public static partial class LogEntryClassifier
{
    public static LogEntry Classify(LogRecord record)
    {
        var lines = record.Message.Split('\n', 2);

        if (lines.Length == 2)
        {
            return new ExceptionLogEntry(record with { Message = lines[0] }, lines[1].TrimEnd());
        }

        var match = MetricPattern().Match(record.Message);

        return match.Success
            ? new MetricLogEntry(record, match.Groups["name"].Value,
                double.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture))
            : new SimpleLogEntry(record);
    }

    [GeneratedRegex(@"^(?<name>[\p{L}\w.]+)=(?<value>-?\d+(\.\d+)?)$")]
    private static partial Regex MetricPattern();
}
