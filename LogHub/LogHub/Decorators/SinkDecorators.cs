using System.Diagnostics.CodeAnalysis;
using LogHub.Core;
using LogHub.Sinks;

namespace LogHub.Decorators;

/// <summary>Замер времени записи. Измеряет и неудачные записи, поэтому внутри повтора видна каждая попытка.</summary>
public sealed class TimingSink(ILogSink inner, TimeProvider clock, Action<TimeSpan> onMeasured) : ILogSink, IDisposable
{
    public void Write(LogRecord record, string text)
    {
        var start = clock.GetTimestamp();

        try
        {
            inner.Write(record, text);
        }
        finally
        {
            onMeasured(clock.GetElapsedTime(start));
        }
    }

    public void Dispose() => (inner as IDisposable)?.Dispose();
}

/// <summary>Повтор при ошибке: всего до attempts попыток, затем последнее исключение выбрасывается.</summary>
public sealed class RetrySink(ILogSink inner, int attempts) : ILogSink, IDisposable
{
    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Повтор применяется к любому сбою записи; последнее исключение выбрасывается.")]
    public void Write(LogRecord record, string text)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                inner.Write(record, text);
                return;
            }
            catch (Exception) when (attempt < attempts)
            {
                // Пробуем ещё раз.
            }
        }
    }

    public void Dispose() => (inner as IDisposable)?.Dispose();
}

/// <summary>
/// Буферизация: записи накапливаются и передаются пачкой. Остаток буфера уходит при Dispose,
/// иначе последняя неполная порция потерялась бы.
/// </summary>
public sealed class BufferingSink(ILogSink inner, int size) : ILogSink, IDisposable
{
    private readonly List<(LogRecord Record, string Text)> _buffer = [];

    public int Pending => _buffer.Count;

    public void Write(LogRecord record, string text)
    {
        // Сброс до добавления: если приёмник упал, запись ещё не в буфере и повтор не создаст дубликата.
        if (_buffer.Count >= size)
        {
            Flush();
        }

        _buffer.Add((record, text));
    }

    public void Flush()
    {
        while (_buffer.Count > 0)
        {
            var (record, text) = _buffer[0];
            inner.Write(record, text);
            _buffer.RemoveAt(0);
        }
    }

    public void Dispose()
    {
        Flush();
        (inner as IDisposable)?.Dispose();
    }
}
