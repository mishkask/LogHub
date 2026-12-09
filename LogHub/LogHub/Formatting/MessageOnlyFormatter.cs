using LogHub.Core;

namespace LogHub.Formatting;

public sealed class MessageOnlyFormatter : ILogFormatter
{
    public string Format(LogRecord record) => record.Message;
}
