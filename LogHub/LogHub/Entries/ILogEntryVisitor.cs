namespace LogHub.Entries;

/// <summary>Операция над записями. Появление нового вида записи ломает сборку каждого посетителя.</summary>
public interface ILogEntryVisitor
{
    void Visit(SimpleLogEntry entry);

    void Visit(ExceptionLogEntry entry);

    void Visit(MetricLogEntry entry);
}
