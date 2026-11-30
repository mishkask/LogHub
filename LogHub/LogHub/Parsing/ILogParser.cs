using System.Diagnostics.CodeAnalysis;
using LogHub.Core;

namespace LogHub.Parsing;

public interface ILogParser
{
    /// <returns>false, если строка не соответствует формату.</returns>
    bool TryParse(string line, [NotNullWhen(true)] out LogRecord? record);
}
