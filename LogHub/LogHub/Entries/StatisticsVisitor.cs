namespace LogHub.Entries;

/// <summary>Посетитель «подсчёт статистики»: сколько записей каждого вида.</summary>
public sealed class StatisticsVisitor : ILogEntryVisitor
{
    public int Simple { get; private set; }

    public int Exceptions { get; private set; }

    public int Metrics { get; private set; }

    public void Visit(SimpleLogEntry entry) => Simple++;

    public void Visit(ExceptionLogEntry entry) => Exceptions++;

    public void Visit(MetricLogEntry entry) => Metrics++;
}
