namespace LogHub.Configuration;

public static class ConfigFile
{
    public static IReadOnlyDictionary<string, string> Load(string path) =>
        File.Exists(path) ? ConfigParser.Parse(File.ReadAllLines(path)) : ConfigParser.Defaults();
}
