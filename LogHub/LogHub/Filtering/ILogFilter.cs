using LogHub.Core;

namespace LogHub.Filtering;

public interface ILogFilter
{
    bool Accepts(LogRecord record);
}
