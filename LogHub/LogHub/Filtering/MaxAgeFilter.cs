using LogHub.Core;

namespace LogHub.Filtering;

/// <summary>Звено «по возрасту записи»: отбрасывает записи старше заданного срока.</summary>
public sealed class MaxAgeFilter(TimeSpan maxAge, TimeProvider clock) : FilterHandler
{
    protected override bool Check(LogRecord record) => clock.GetLocalNow().DateTime - record.Date <= maxAge;
}
