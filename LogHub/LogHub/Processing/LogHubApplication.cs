using LogHub.Importing;

namespace LogHub.Processing;

public sealed class LogHubApplication(LogProcessor processor, ILogImporter importer)
{
    public ProcessingResult Run() => processor.Process(importer);
}
