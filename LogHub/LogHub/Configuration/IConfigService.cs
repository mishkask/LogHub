namespace LogHub.Configuration;

public interface IConfigService
{
    /// <exception cref="KeyNotFoundException">Ключ не задан.</exception>
    string GetValue(string key);

    void SetValue(string key, string value);
}
