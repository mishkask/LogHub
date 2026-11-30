using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Sinks;

namespace LogHub.Processing;

/// <summary>
/// Фильтрует, форматирует и записывает. Откуда берутся записи, решает
/// переданная стратегия импорта.
/// </summary>
public sealed class LogProcessor(MinSeverityFilter filter, ILogFormatter formatter, ILogSink sink)
{
    public ProcessingResult Process(ILogImporter importer)
    {
        var written = 0;
        var skipped = 0;

        foreach (var item in importer.Import())
        {
            if (item.Record is not { } record || !filter.Accepts(record))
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
