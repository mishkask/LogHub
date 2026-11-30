namespace LogHub.Sinks;

public sealed class SinkCatalog(IEnumerable<ISinkFactory> factories)
{
    private readonly Dictionary<string, ISinkFactory> _factories =
        factories.ToDictionary(factory => factory.Name, StringComparer.Ordinal);

    public ILogSink Open(IReadOnlyDictionary<string, string> settings)
    {
        var name = settings["sink"];

        return _factories.TryGetValue(name, out var factory)
            ? factory.Open(settings)
            : throw new NotSupportedException($"Приёмник '{name}' не поддерживается");
    }
}
