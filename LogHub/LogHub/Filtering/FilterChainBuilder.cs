using LogHub.Configuration;

namespace LogHub.Filtering;

/// <summary>Строит цепочку в порядке, который задан настройкой «filters» (имена через запятую).</summary>
public sealed class FilterChainBuilder(IEnumerable<IFilterFactory> factories, IConfigService config)
{
    private readonly Dictionary<string, IFilterFactory> _factories =
        factories.ToDictionary(factory => factory.Name, StringComparer.Ordinal);

    public FilterChain Build()
    {
        var names = config.GetValue("filters")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return new FilterChain(names.Select(name => _factories.TryGetValue(name, out var factory)
            ? factory.Create(config)
            : throw new NotSupportedException($"Фильтр '{name}' не поддерживается")));
    }
}
