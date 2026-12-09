using LogHub.Configuration;
using LogHub.Core;

namespace LogHub.Sinks;

/// <summary>
/// Приёмник, названный в настройках. Открывается при создании и освобождается
/// вместе с контейнером.
/// </summary>
public sealed class ConfiguredSink(SinkCatalog catalog, IConfigService config) : ILogSink, IDisposable
{
    private readonly ILogSink _inner = catalog.Open(config);

    public void Write(LogRecord record, string text) => _inner.Write(record, text);

    public void Dispose() => (_inner as IDisposable)?.Dispose();
}
