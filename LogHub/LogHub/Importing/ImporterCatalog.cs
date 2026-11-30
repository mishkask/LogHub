using LogHub.Configuration;

namespace LogHub.Importing;

public sealed class ImporterCatalog(IEnumerable<IImporterFactory> factories)
{
    private readonly Dictionary<string, IImporterFactory> _factories =
        factories.ToDictionary(factory => factory.Name, StringComparer.Ordinal);

    public ILogImporter Create(IConfigService config)
    {
        var name = config.GetValue("source");

        return _factories.TryGetValue(name, out var factory)
            ? factory.Create(config)
            : throw new NotSupportedException($"Источник '{name}' не поддерживается");
    }
}
