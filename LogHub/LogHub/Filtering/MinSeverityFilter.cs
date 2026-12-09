using LogHub.Core;

namespace LogHub.Filtering;

/// <summary>Звено «по уровню важности».</summary>
public sealed class MinSeverityFilter(FilterOptions options) : FilterHandler
{
    private readonly int _minRank = SeverityScale.Rank(options.MinSeverity);

    protected override bool Check(LogRecord record) => SeverityScale.Rank(record.Severity) >= _minRank;
}
