using LogHub.Configuration;
using LogHub.Importing;

namespace LogHub.Composition.Importers;

/// <summary>Источник «stacktrace»: многострочный файл.</summary>
public sealed class StackTraceImporterFactory : IImporterFactory
{
    public string Name => "stacktrace";

    public ILogImporter Create(IConfigService config) =>
        new StackTraceImporter(() => File.OpenText(config.GetValue("input")));
}
