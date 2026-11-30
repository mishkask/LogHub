using LogHub.Core;

namespace LogHub.Filtering;

public sealed class MinSeverityFilter(string minSeverity) : ILogFilter
{
    private readonly int _minRank = SeverityScale.Rank(minSeverity);

    public bool Accepts(LogRecord record) => SeverityScale.Rank(record.Severity) >= _minRank;
}
