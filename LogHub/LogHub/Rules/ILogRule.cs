using LogHub.Core;
using LogHub.Filtering;

namespace LogHub.Rules;

/// <summary>Правило фильтрации. Лист и составной узел реализуют один интерфейс — клиент их не различает.</summary>
public interface ILogRule
{
    bool Matches(LogRecord record);
}

public sealed class SeverityAtLeast(string severity) : ILogRule
{
    private readonly int _rank = SeverityScale.Rank(severity);

    public bool Matches(LogRecord record) => SeverityScale.Rank(record.Severity) >= _rank;
}

public sealed class MessageContains(string text) : ILogRule
{
    public bool Matches(LogRecord record) => record.Message.Contains(text, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Составной узел «И» (And). Пустое И истинно.</summary>
public sealed class AndRule(params ILogRule[] rules) : ILogRule
{
    public bool Matches(LogRecord record) => rules.All(rule => rule.Matches(record));
}

/// <summary>Составной узел «ИЛИ» (Or). Пустое ИЛИ ложно.</summary>
public sealed class OrRule(params ILogRule[] rules) : ILogRule
{
    public bool Matches(LogRecord record) => rules.Any(rule => rule.Matches(record));
}

public sealed class NotRule(ILogRule rule) : ILogRule
{
    public bool Matches(LogRecord record) => !rule.Matches(record);
}

/// <summary>Звено цепочки фильтров, в которое можно вставить любое правило.</summary>
public sealed class RuleFilter(ILogRule rule) : FilterHandler
{
    protected override bool Check(LogRecord record) => rule.Matches(record);
}
