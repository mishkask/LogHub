using LogHub.Reading;

namespace LogHub.Processing;

public sealed class LogHubApplication(LogProcessor processor, ILineSource source)
{
    public ProcessingResult Run() => processor.Process(source);
}
