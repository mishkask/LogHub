using System.Globalization;
using LogHub.Configuration;
using LogHub.Sinks;
using LogHub.Sinks.TextFile;

namespace LogHub.Composition.Sinks;

public sealed class FileSinkFactory : ISinkFactory
{
    public string Name => "file";

    public ILogSink Open(IConfigService config)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"logs-{DateTime.Now:yyyyMMdd}.txt");
        return new FileSink(new StreamWriter(path, append: true));
    }
}
