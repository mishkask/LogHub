using LogHub.Core;

namespace LogHub.Filtering;

public sealed class MinSeverityFilter(FilterOptions options)
{
    private readonly int _minRank = SeverityScale.Rank(options.MinSeverity);

    public bool Accepts(LogRecord record) => SeverityScale.Rank(record.Severity) >= _minRank;
}
