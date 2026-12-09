using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using LogHub.Core;

namespace LogHub.Importing;

/// <summary>
/// Вариант 9. Запись начинается строкой «гггг-мм-дд чч:мм:сс [УРОВЕНЬ] сообщение».
/// За ней идут строки исключения и stack trace, они склеиваются с заголовком.
/// </summary>
public sealed partial class StackTraceImporter(Func<TextReader> openReader) : TextImporterBase(openReader)
{
    private static readonly Dictionary<string, string> Levels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DEBUG"] = "Debug",
        ["INFO"] = "Info",
        ["WARN"] = "Warning",
        ["WARNING"] = "Warning",
        ["ERROR"] = "Error",
        ["CRITICAL"] = "Critical",
        ["FATAL"] = "Critical",
    };

    // Всё, что начинается с даты, открывает новую запись, даже испорченную:
    // иначе она приклеилась бы к предыдущей.
    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}[ T]")]
    private static partial Regex StartsWithDate();

    // Отступ, «at …», «Caused by: …», «--- …» или имя типа исключения.
    [GeneratedRegex(@"^(\s+\S|at\s|Caused by:|--- |[\w.]+(Exception|Error)\b)")]
    private static partial Regex Continuation();

    [GeneratedRegex(@"^(?<date>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}) \[(?<level>\w+)\] ?(?<message>.*)$")]
    private static partial Regex Header();

    protected override IEnumerable<string> Read()
    {
        StringBuilder? current = null;

        foreach (var line in ReadLines())
        {
            if (current is not null && !StartsWithDate().IsMatch(line) && Continuation().IsMatch(line))
            {
                current.Append('\n').Append(line);
                continue;
            }

            if (current is not null)
            {
                yield return current.ToString();
                current = null;
            }

            if (StartsWithDate().IsMatch(line))
            {
                current = new StringBuilder(line);
            }
            else
            {
                // Посторонняя строка или продолжение без заголовка.
                yield return line;
            }
        }

        if (current is not null)
        {
            yield return current.ToString();
        }
    }

    protected override LogRecord? Parse(string raw)
    {
        var lines = raw.Split('\n', 2);
        var match = Header().Match(lines[0]);

        if (!match.Success || !DateTime.TryParseExact(
                match.Groups["date"].Value, "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return null;
        }

        var level = match.Groups["level"].Value;
        var message = match.Groups["message"].Value.Trim();
        if (lines.Length == 2)
        {
            message += "\n" + lines[1];
        }

        // Неизвестный уровень остаётся как есть: решение о нём принимает проверка.
        return new LogRecord(date, Levels.GetValueOrDefault(level, level), message);
    }

    // Переопределённый хук: уровень должен быть известен, а сообщение не пустым.
    protected override bool Validate(LogRecord record) =>
        Levels.ContainsValue(record.Severity) && !string.IsNullOrWhiteSpace(record.Message);
}
