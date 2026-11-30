using LogHub.Core;

namespace LogHub.Formatting;

public interface ILogFormatter
{
    string Format(LogRecord record);
}
