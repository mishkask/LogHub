using LogHub.Configuration;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Processing;
using LogHub.Reading;
using LogHub.Sinks;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub.Composition;

/// <summary>Единственное место, где конкретные классы соединяются друг с другом.</summary>
public static class CompositionRoot
{
    public static IServiceCollection AddLogHub(
        this IServiceCollection services, IReadOnlyDictionary<string, string> settings, string logPath)
    {
        // connection необязателен, поэтому значение по умолчанию задаётся здесь.
        var effective = new Dictionary<string, string>(settings);
        effective.TryAdd("connection", "local");

        services.AddSingleton<IConfigService>(new ConfigService(effective));
        services.AddSingleton(new InputOptions(logPath));
        services.AddSingleton(new FilterOptions(effective["minSeverity"]));

        services.AddSingleton<ILineSource, FileLineSource>();
        services.AddSingleton<MinSeverityFilter>();
        services.AddSingleton(typeof(ILogFormatter), FormatterType(effective["format"]));

        foreach (var factory in DiscoverSinkFactories())
        {
            services.AddSingleton(typeof(ISinkFactory), factory);
        }

        services.AddSingleton<SinkCatalog>();
        services.AddSingleton<ILogSink, ConfiguredSink>();
        services.AddSingleton<LogProcessor>();
        services.AddSingleton<LogHubApplication>();
        return services;
    }

    public static IEnumerable<Type> DiscoverSinkFactories() =>
        typeof(ISinkFactory).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } &&
                           type.IsAssignableTo(typeof(ISinkFactory)));

    private static Type FormatterType(string format) => format switch
    {
        "plain" => typeof(PlainFormatter),
        "json" => typeof(JsonFormatter),
        "csv" => typeof(CsvFormatter),
        _ => typeof(MessageOnlyFormatter),
    };
}
