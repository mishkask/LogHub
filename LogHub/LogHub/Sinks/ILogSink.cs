using LogHub.Core;

namespace LogHub.Sinks;

/// <summary>
/// Приёмник умеет только записать. Освобождение ресурсов — отдельная роль:
/// приёмник с ресурсами дополнительно реализует IDisposable.
/// </summary>
public interface ILogSink
{
    void Write(LogRecord record, string text);
}
