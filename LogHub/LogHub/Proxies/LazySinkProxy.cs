using LogHub.Core;
using LogHub.Sinks;

namespace LogHub.Proxies;

/// <summary>
/// Виртуальный заместитель: настоящий приёмник (например, соединение с БД) создаётся при первой
/// записи, а не при старте. Если записей не было, ресурс так и не открывается.
/// </summary>
public sealed class LazySinkProxy(Func<ILogSink> open) : ILogSink, IDisposable
{
    private ILogSink? _real;

    public bool IsOpened => _real is not null;

    public void Write(LogRecord record, string text)
    {
        _real ??= open();
        _real.Write(record, text);
    }

    public void Dispose() => (_real as IDisposable)?.Dispose();
}
