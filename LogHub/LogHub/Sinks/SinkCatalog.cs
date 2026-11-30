using LogHub.Configuration;

namespace LogHub.Sinks;

public sealed class SinkCatalog(IEnumerable<ISinkFactory> factories)
{
    private readonly Dictionary<string, ISinkFactory> _factories =
        factories.ToDictionary(factory => factory.Name, StringComparer.Ordinal);

    public ILogSink Open(IConfigService config)
    {
        var name = config.GetValue("sink");

        return _factories.TryGetValue(name, out var factory)
            ? factory.Open(config)
            : throw new NotSupportedException($"Приёмник '{name}' не поддерживается");
    }
}
