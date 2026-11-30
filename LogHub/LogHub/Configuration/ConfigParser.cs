namespace LogHub.Configuration;

/// <summary>Разбирает строки вида «ключ=значение». Файлы не читает.</summary>
public static class ConfigParser
{
    // Значения по умолчанию действуют, только когда файла настроек нет совсем.
    public static IReadOnlyDictionary<string, string> Defaults() => new Dictionary<string, string>
    {
        ["sink"] = "console",
        ["minSeverity"] = "Info",
        ["format"] = "plain",
    };

    public static IReadOnlyDictionary<string, string> Parse(IEnumerable<string> lines)
    {
        var settings = new Dictionary<string, string>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            var parts = line.Split('=', 2);
            if (parts.Length == 2)
            {
                settings[parts[0].Trim()] = parts[1].Trim();
            }
        }

        return settings;
    }
}
