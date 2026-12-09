using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Processing;
using LogHub.Sinks;

namespace LogHub.Building;

/// <summary>Готовый конвейер: источник, фильтры, формат и приёмник. Получить его можно только от строителя.</summary>
public sealed class Pipeline
{
    private readonly ILogImporter _source;
    private readonly LogProcessor _processor;

    internal Pipeline(ILogImporter source, FilterChain filters, ILogFormatter formatter, ILogSink sink)
    {
        _source = source;
        _processor = new LogProcessor(filters, formatter, sink);
    }

    public ProcessingResult Run() => _processor.Process(_source);
}
