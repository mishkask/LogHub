using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Reading;
using LogHub.Sinks;

namespace LogHub.Processing;

/// <summary>Задаёт только порядок шагов: чтение, разбор, фильтр, формат, запись.</summary>
public sealed class LogProcessor(ILogParser parser, ILogFilter filter, ILogFormatter formatter, ILogSink sink)
{
    public ProcessingResult Process(ILineSource source)
    {
        var written = 0;
        var skipped = 0;

        foreach (var line in source.ReadLines())
        {
            if (!parser.TryParse(line, out var record) || !filter.Accepts(record))
            {
                skipped++;
                continue;
            }

            sink.Write(record, formatter.Format(record));
            written++;
        }

        return new ProcessingResult(written, skipped);
    }
}
