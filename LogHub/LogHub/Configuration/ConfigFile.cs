namespace LogHub.Configuration;

public static class ConfigFile
{
    public static IReadOnlyDictionary<string, string> Load(string path) =>
        File.Exists(path)
            ? ProfileResolver.Resolve(ConfigParser.Parse(File.ReadAllLines(path)), LoadProfile)
            : ConfigParser.Defaults();

    // Отсутствие названного профиля — ошибка: молча брать значения по умолчанию нельзя.
    private static IReadOnlyDictionary<string, string> LoadProfile(string name) =>
        ConfigParser.Parse(File.ReadAllLines(Path.Combine("profiles", name + ".config")));
}
