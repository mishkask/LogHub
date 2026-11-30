using LogHub.Core;
using LogHub.Parsing;

namespace LogHub.Importing;

public sealed class InMemoryImporter(IReadOnlyList<string> lines) : LogImporterBase
{
    protected override IEnumerable<string> Read() => lines;

    protected override LogRecord? Parse(string raw) => PipeLogParser.Parse(raw);
}
