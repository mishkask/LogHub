using LogHub.Events;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Mediation;
using LogHub.Sinks;

namespace LogHub.Processing;

/// <summary>
/// Конвейер: цепочка фильтров → форматирование → запись → уведомление подписчиков.
/// Откуда берутся записи, решает переданная стратегия импорта; с импортёром конвейер связан
/// только через посредника (монитор нагрузки), а не напрямую.
/// </summary>
public sealed class LogProcessor(
    FilterChain filters,
    ILogFormatter formatter,
    ILogSink sink,
    PipelineEvents? events = null,
    LoadMonitor? monitor = null)
{
    public ProcessingResult Process(ILogImporter importer)
    {
        var written = 0;
        var skipped = 0;

        while (true)
        {
            foreach (var item in importer.Import())
            {
                if (item.Record is not { } record || !filters.Accepts(record))
                {
                    skipped++;
                    continue;
                }

                var text = formatter.Format(record);
                sink.Write(record, text);
                written++;

                events?.Publish(record, text);
                monitor?.Count();
            }

            // Импортёр остановили из-за перегрузки: нагрузка снята — просим продолжить.
            if (monitor is not { IsOverloaded: true })
            {
                return new ProcessingResult(written, skipped);
            }

            monitor.Relieve();
        }
    }
}
