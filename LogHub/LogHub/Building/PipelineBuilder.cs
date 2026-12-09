using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Rules;
using LogHub.Sinks;

namespace LogHub.Building;

/// <summary>
/// Fluent-строитель. Источник и приёмник обязательны: без них Build бросает исключение
/// с названием пропущенного шага, поэтому недособранный конвейер получить нельзя.
/// </summary>
public sealed class PipelineBuilder
{
    private readonly List<FilterHandler> _filters = [];
    private ILogImporter? _source;
    private ILogSink? _sink;
    private ILogFormatter _formatter = new PlainFormatter();

    public PipelineBuilder FromFile(string path)
    {
        _source = new PipeTextImporter(() => File.OpenText(path));
        return this;
    }

    public PipelineBuilder FromImporter(ILogImporter importer)
    {
        _source = importer;
        return this;
    }

    public PipelineBuilder FilterBySeverity(string minSeverity)
    {
        _filters.Add(new MinSeverityFilter(new FilterOptions(minSeverity)));
        return this;
    }

    public PipelineBuilder FilterBy(ILogRule rule)
    {
        _filters.Add(new RuleFilter(rule));
        return this;
    }

    public PipelineBuilder FormatWith(ILogFormatter formatter)
    {
        _formatter = formatter;
        return this;
    }

    public PipelineBuilder WriteTo(ILogSink sink)
    {
        _sink = sink;
        return this;
    }

    public Pipeline Build() => new(
        _source ?? throw new InvalidOperationException("Не задан источник: вызовите FromFile или FromImporter"),
        new FilterChain(_filters),
        _formatter,
        _sink ?? throw new InvalidOperationException("Не задан приёмник: вызовите WriteTo"));
}
