using LogHub.Core;

namespace LogHub.Filtering;

/// <summary>
/// Звено цепочки обязанностей. Звено само решает, отвергнуть запись или передать её дальше;
/// о составе цепочки оно ничего не знает.
/// </summary>
public abstract class FilterHandler
{
    private FilterHandler? _next;

    /// <summary>Присоединяет следующее звено и возвращает его, чтобы цепочку можно было строить подряд.</summary>
    public FilterHandler SetNext(FilterHandler next) => _next = next;

    /// <summary>Запись принята, если её принимает это звено и все звенья после него.</summary>
    public bool Accepts(LogRecord record) => Check(record) && (_next?.Accepts(record) ?? true);

    protected abstract bool Check(LogRecord record);
}
