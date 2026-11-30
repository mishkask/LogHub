using LogHub.Configuration;
using LogHub.Importing;

namespace LogHub.Composition.Importers;

/// <summary>Источник «memory»: строки из настройки memory.</summary>
public sealed class InMemoryImporterFactory : IImporterFactory
{
    public string Name => "memory";

    public ILogImporter Create(IConfigService config) =>
        new InMemoryImporter(config.GetValue("memory").Split(';', StringSplitOptions.RemoveEmptyEntries));
}
