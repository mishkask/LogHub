using LogHub.Configuration;

namespace LogHub.Importing;

public interface IImporterFactory
{
    string Name { get; }

    ILogImporter Create(IConfigService config);
}
