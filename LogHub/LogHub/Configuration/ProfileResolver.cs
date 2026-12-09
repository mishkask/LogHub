namespace LogHub.Configuration;

/// <summary>
/// Накладывает основной файл настроек на выбранный профиль.
/// Ключи основного файла важнее ключей профиля.
/// </summary>
public static class ProfileResolver
{
    public static IReadOnlyDictionary<string, string> Resolve(
        IReadOnlyDictionary<string, string> main,
        Func<string, IReadOnlyDictionary<string, string>> loadProfile)
    {
        if (!main.TryGetValue("profile", out var name))
        {
            return main;
        }

        var result = new Dictionary<string, string>(loadProfile(name));
        foreach (var (key, value) in main)
        {
            result[key] = value;
        }

        return result;
    }
}
