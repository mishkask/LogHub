using LogHub.Configuration;
using LogHub.Importing;

namespace LogHub.Composition.Importers;

/// <summary>Источник «pipe»: файл «дата|уровень|сообщение».</summary>
public sealed class PipeImporterFactory : IImporterFactory
{
    public string Name => "pipe";

    public ILogImporter Create(IConfigService config) =>
        new PipeTextImporter(() => File.OpenText(config.GetValue("input")));
}
