using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Sinks;
using LogHub.Sinks.ConsoleOutput;

namespace LogHub.Building;

/// <summary>Классический строитель: набор шагов сборки, не знающий, в каком порядке их вызывают.</summary>
public interface IPipelineBuilder
{
    void SetSource(ILogImporter source);

    void SetMinSeverity(string severity);

    void SetFormatter(ILogFormatter formatter);

    void SetSink(ILogSink sink);

    Pipeline Build();
}

public sealed class StandardPipelineBuilder : IPipelineBuilder
{
    private readonly PipelineBuilder _inner = new();

    public void SetSource(ILogImporter source) => _inner.FromImporter(source);

    public void SetMinSeverity(string severity) => _inner.FilterBySeverity(severity);

    public void SetFormatter(ILogFormatter formatter) => _inner.FormatWith(formatter);

    public void SetSink(ILogSink sink) => _inner.WriteTo(sink);

    public Pipeline Build() => _inner.Build();
}

/// <summary>Директор знает порядок шагов и готовые рецепты; конкретный строитель ему безразличен.</summary>
public sealed class PipelineDirector(IPipelineBuilder builder)
{
    /// <summary>Рецепт по умолчанию: файл «app.log», предупреждения и выше, вывод в консоль.</summary>
    public Pipeline BuildDefault() => Build(
        new PipeTextImporter(() => File.OpenText("app.log")), new ConsoleSink(), "Warning");

    public Pipeline Build(ILogImporter source, ILogSink sink, string minSeverity)
    {
        builder.SetSource(source);
        builder.SetMinSeverity(minSeverity);
        builder.SetFormatter(new PlainFormatter());
        builder.SetSink(sink);
        return builder.Build();
    }
}
