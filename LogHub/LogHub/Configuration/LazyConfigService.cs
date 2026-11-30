using System.Collections.Concurrent;

namespace LogHub.Configuration;

/// <summary>Синглтон на Lazy&lt;T&gt;. Оставлен для сравнения, приложение его не использует.</summary>
public sealed class LazyConfigService : IConfigService
{
    private static readonly Lazy<LazyConfigService> Holder = new(() => new LazyConfigService());

    private readonly ConcurrentDictionary<string, string> _values = new(StringComparer.Ordinal);

    private LazyConfigService()
    {
    }

    public static LazyConfigService Instance() => Holder.Value;

    public string GetValue(string key) => _values.TryGetValue(key, out var value)
        ? value
        : throw new KeyNotFoundException($"Ключ '{key}' не задан");

    public void SetValue(string key, string value) => _values[key] = value;
}
