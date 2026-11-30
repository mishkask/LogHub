using System.Globalization;

namespace LogHub.Sinks.TextFile;

public sealed class FileSinkFactory : ISinkFactory
{
    public string Name => "file";

    public ILogSink Open(IReadOnlyDictionary<string, string> settings)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"logs-{DateTime.Now:yyyyMMdd}.txt");
        return new FileSink(new StreamWriter(path, append: true));
    }
}
