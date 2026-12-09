using System.Globalization;
using LogHub.Configuration;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Importing;
using LogHub.Mediation;
using LogHub.Events;
using LogHub.Processing;
using LogHub.Sinks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogHub.Composition;

/// <summary>Единственное место, где конкретные классы соединяются друг с другом.</summary>
public static class CompositionRoot
{
    public static IServiceCollection AddLogHub(
        this IServiceCollection services, IReadOnlyDictionary<string, string> settings, string logPath)
    {
        // Необязательные настройки: значения по умолчанию задаются здесь.
        var effective = new Dictionary<string, string>(settings);
        effective.TryAdd("connection", "local");
        effective.TryAdd("source", "pipe");
        effective.TryAdd("memory", "");
        effective.TryAdd("filters", "severity");
        effective.TryAdd("observers", "");
        effective.TryAdd("overloadAfter", int.MaxValue.ToString(CultureInfo.InvariantCulture));
        effective["input"] = logPath;

        services.AddSingleton<IConfigService>(new ConfigService(effective));
        services.AddSingleton(new FilterOptions(effective["minSeverity"]));

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(typeof(ILogFormatter), FormatterType(effective["format"]));

        foreach (var factory in Discover(typeof(IImporterFactory)))
        {
            services.AddSingleton(typeof(IImporterFactory), factory);
        }

        foreach (var factory in Discover(typeof(ISinkFactory)))
        {
            services.AddSingleton(typeof(ISinkFactory), factory);
        }

        foreach (var factory in Discover(typeof(IFilterFactory)))
        {
            services.AddSingleton(typeof(IFilterFactory), factory);
        }

        services.AddSingleton<FilterChainBuilder>();
        services.AddSingleton(provider => provider.GetRequiredService<FilterChainBuilder>().Build());

        // Наблюдатель и посредник.
        services.AddSingleton(_ => ObserverSetup.Create(effective["observers"], Console.Out, Console.Error));
        services.AddSingleton<IPipelineMediator, PipelineMediator>();
        services.AddSingleton(provider => new LoadMonitor(
            provider.GetRequiredService<IPipelineMediator>(),
            int.Parse(effective["overloadAfter"], CultureInfo.InvariantCulture)));

        services.AddSingleton<ImporterCatalog>();
        services.AddSingleton<ConfiguredImporter>();
        services.AddSingleton<ILogImporter>(provider => new ThrottledImporter(
            provider.GetRequiredService<ConfiguredImporter>(), provider.GetRequiredService<IPipelineMediator>()));
        services.AddSingleton<SinkCatalog>();
        services.AddSingleton<ILogSink, ConfiguredSink>();
        services.AddSingleton<LogProcessor>();
        services.AddSingleton<LogHubApplication>();
        return services;
    }

    public static IEnumerable<Type> Discover(Type contract) =>
        contract.Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(contract));

    private static Type FormatterType(string format) => format switch
    {
        "plain" => typeof(PlainFormatter),
        "json" => typeof(JsonFormatter),
        "csv" => typeof(CsvFormatter),
        "jsonl" => typeof(JsonLinesFormatter),
        "entries" => typeof(EntryTextFormatter),
        _ => typeof(MessageOnlyFormatter),
    };
}
