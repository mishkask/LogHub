using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Reading;
using LogHub.Sinks;

namespace LogHub.Composition;

/// <summary>Единственное место, где конкретные классы соединяются друг с другом.</summary>
public static class CompositionRoot
{
    public static void Run(IReadOnlyDictionary<string, string> settings, string logPath)
    {
        ProcessingResult result;
        var sink = new SinkCatalog(DiscoverSinks()).Open(settings);

        // using с null допустим: приёмник без ресурсов освобождать не нужно.
        using (sink as IDisposable)
        {
            var processor = new LogProcessor(
                new PipeLogParser(),
                new MinSeverityFilter(settings["minSeverity"]),
                CreateFormatter(settings["format"]),
                sink);

            result = processor.Process(new FileLineSource(logPath));
        }

        Console.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
    }

    public static IEnumerable<ISinkFactory> DiscoverSinks() =>
        typeof(ISinkFactory).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } &&
                           type.IsAssignableTo(typeof(ISinkFactory)))
            .Select(type => (ISinkFactory)Activator.CreateInstance(type)!);

    private static ILogFormatter CreateFormatter(string format) => format switch
    {
        "plain" => new PlainFormatter(),
        "json" => new JsonFormatter(),
        "csv" => new CsvFormatter(),
        _ => new MessageOnlyFormatter(),
    };
}
