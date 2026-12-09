using LogHub.Core;

namespace LogHub.Sinks.ConsoleOutput;

public sealed class ConsoleSink : ILogSink
{
    public void Write(LogRecord record, string text)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = record.Severity is "Error" or "Critical"
            ? ConsoleColor.Red
            : ConsoleColor.Gray;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
