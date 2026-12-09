using System.Globalization;
using LogHub.Entries;

namespace LogHub.Events;

/// <summary>Счётчик обработанных записей (push).</summary>
public sealed class CountingObserver : IPushObserver
{
    public int Count { get; private set; }

    public void OnProcessed(RecordProcessed notification) => Count++;
}

/// <summary>Алерт на записи уровня Critical (push).</summary>
public sealed class CriticalAlertObserver(TextWriter output) : IPushObserver
{
    public int Alerts { get; private set; }

    public void OnProcessed(RecordProcessed notification)
    {
        if (notification.Record.Severity != "Critical")
        {
            return;
        }

        Alerts++;
        output.WriteLine($"ALERT: {notification.Record.Message}");
    }
}

/// <summary>Писатель в консоль (push).</summary>
public sealed class ConsoleWriterObserver(TextWriter output) : IPushObserver
{
    public void OnProcessed(RecordProcessed notification) => output.WriteLine($"> {notification.Text}");
}

/// <summary>Статистика по видам записей: подписчик применяет к записи посетителя (push).</summary>
public sealed class StatisticsObserver : IPushObserver
{
    public StatisticsVisitor Statistics { get; } = new();

    public void OnProcessed(RecordProcessed notification) =>
        LogEntryClassifier.Classify(notification.Record).Accept(Statistics);
}

/// <summary>Счётчик, который сам забирает число у источника (pull).</summary>
public sealed class PullCountingObserver : IPullObserver
{
    public int Count { get; private set; }

    public void OnChanged(IProcessingState state) => Count = state.Processed;
}

/// <summary>Алерт, который сам запрашивает последнюю запись (pull).</summary>
public sealed class PullCriticalAlertObserver(TextWriter output) : IPullObserver
{
    public int Alerts { get; private set; }

    public void OnChanged(IProcessingState state)
    {
        if (state.Last is not { Severity: "Critical" } last)
        {
            return;
        }

        Alerts++;
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"ALERT: {last.Message}"));
    }
}
