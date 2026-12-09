using LogHub.Core;

namespace LogHub.Entries;

/// <summary>
/// Запись лога определённого вида. Accept объявлен абстрактным и переопределяется в каждом
/// конкретном классе: только там тип this известен компилятору точно, и он выбирает нужную
/// перегрузку Visit. В базовом классе this имел бы тип LogEntry, и выбор перегрузки был бы невозможен.
/// </summary>
public abstract class LogEntry(LogRecord record)
{
    public LogRecord Record { get; } = record;

    public abstract void Accept(ILogEntryVisitor visitor);
}

public sealed class SimpleLogEntry(LogRecord record) : LogEntry(record)
{
    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}

public sealed class ExceptionLogEntry(LogRecord record, string stackTrace) : LogEntry(record)
{
    public string StackTrace { get; } = stackTrace;

    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}

public sealed class MetricLogEntry(LogRecord record, string name, double value) : LogEntry(record)
{
    public string Name { get; } = name;

    public double Value { get; } = value;

    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}
