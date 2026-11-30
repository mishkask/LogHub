using System.Collections.Concurrent;

namespace LogHub.Configuration;

/// <summary>Классический синглтон. Оставлен для сравнения, приложение его не использует.</summary>
public sealed class ClassicConfigService : IConfigService
{
    private static readonly Lock Sync = new();
    private static volatile ClassicConfigService? _instance;

    private readonly ConcurrentDictionary<string, string> _values = new(StringComparer.Ordinal);

    private ClassicConfigService()
    {
    }

    public static ClassicConfigService Instance()
    {
        if (_instance is null)
        {
            lock (Sync)
            {
                _instance ??= new ClassicConfigService();
            }
        }

        return _instance;
    }

    public string GetValue(string key) => _values.TryGetValue(key, out var value)
        ? value
        : throw new KeyNotFoundException($"Ключ '{key}' не задан");

    public void SetValue(string key, string value) => _values[key] = value;
}
