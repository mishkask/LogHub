using System.Collections.Concurrent;

namespace LogHub.Configuration;

/// <summary>Обычный класс. Сколько будет экземпляров, решает контейнер.</summary>
public sealed class ConfigService : IConfigService
{
    private readonly ConcurrentDictionary<string, string> _values;

    public ConfigService(IReadOnlyDictionary<string, string> initial) =>
        _values = new ConcurrentDictionary<string, string>(initial, StringComparer.Ordinal);

    public string GetValue(string key) => _values.TryGetValue(key, out var value)
        ? value
        : throw new KeyNotFoundException($"Ключ '{key}' не задан");

    public void SetValue(string key, string value) => _values[key] = value;
}
