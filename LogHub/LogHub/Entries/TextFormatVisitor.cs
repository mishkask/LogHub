using System.Globalization;

namespace LogHub.Entries;

/// <summary>Посетитель «форматирование в текст»: результат последнего посещения лежит в Text.</summary>
public sealed class TextFormatVisitor : ILogEntryVisitor
{
    public string Text { get; private set; } = "";

    public void Visit(SimpleLogEntry entry) => Text = Head(entry);

    public void Visit(ExceptionLogEntry entry) => Text = $"{Head(entry)}{Environment.NewLine}{entry.StackTrace}";

    public void Visit(MetricLogEntry entry) =>
        Text = $"{Head(entry)} [метрика {entry.Name} = {entry.Value.ToString(CultureInfo.InvariantCulture)}]";

    private static string Head(LogEntry entry) =>
        $"{entry.Record.Date:yyyy-MM-dd HH:mm:ss} [{entry.Record.Severity}] {entry.Record.Message}";
}
