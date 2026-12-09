namespace LogHub.Proxies;

/// <summary>Справочник, чтение которого дорогое: например, сервис с описаниями уровней.</summary>
public interface IReferenceData
{
    string Lookup(string key);
}

/// <summary>
/// Кэширующий заместитель: к настоящему справочнику обращается один раз на ключ.
/// В отличие от декоратора может вообще не вызвать обёрнутый объект.
/// </summary>
public sealed class CachingReferenceProxy(IReferenceData real) : IReferenceData
{
    private readonly Dictionary<string, string> _cache = new(StringComparer.Ordinal);

    public string Lookup(string key)
    {
        if (!_cache.TryGetValue(key, out var value))
        {
            value = real.Lookup(key);
            _cache[key] = value;
        }

        return value;
    }
}

/// <summary>Справочник уровней важности с описаниями.</summary>
public sealed class SeverityDescriptions : IReferenceData
{
    public string Lookup(string key) => key switch
    {
        "Debug" => "отладочное сообщение",
        "Info" => "обычное событие",
        "Warning" => "предупреждение, требует внимания",
        "Error" => "ошибка операции",
        "Critical" => "сбой, требующий немедленного вмешательства",
        _ => "неизвестный уровень",
    };
}
