using LogHub.Configuration;

namespace LogHub.Importing;

/// <summary>Импортёр, названный в настройках.</summary>
public sealed class ConfiguredImporter(ImporterCatalog catalog, IConfigService config) : ILogImporter
{
    private readonly ILogImporter _inner = catalog.Create(config);

    public IEnumerable<ImportItem> Import() => _inner.Import();
}
