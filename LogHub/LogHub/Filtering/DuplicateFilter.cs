using LogHub.Core;

namespace LogHub.Filtering;

/// <summary>Звено «отсечение дубликатов»: запись с тем же временем, уровнем и текстом пропускается один раз.</summary>
public sealed class DuplicateFilter : FilterHandler
{
    private readonly HashSet<LogRecord> _seen = [];

    protected override bool Check(LogRecord record) => _seen.Add(record);
}
