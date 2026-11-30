using LogHub.Core;

namespace LogHub.Sinks.TextFile;

/// <summary>Пишет в любой TextWriter, поэтому проверяется без диска.</summary>
public sealed class FileSink(TextWriter writer) : ILogSink, IDisposable
{
    public void Write(LogRecord record, string text)
    {
        writer.WriteLine(text);
        writer.Flush();
    }

    public void Dispose() => writer.Dispose();
}
