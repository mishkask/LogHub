using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Graphs;
using LogHub.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub;

/// <summary>
/// Фасад: одна точка входа, за которой прячется вся сборка конвейера — настройки, контейнер,
/// импортёр, фильтры, формат, приёмник и освобождение ресурсов. Клиенту внутренние типы не нужны.
/// </summary>
public static class LogHubSystem
{
    /// <summary>Настройки по умолчанию: файл «дата|уровень|сообщение», уровень Info и выше, вывод в консоль.</summary>
    public static IReadOnlyDictionary<string, string> DefaultConfig { get; } = new Dictionary<string, string>
    {
        ["source"] = "pipe",
        ["sink"] = "console",
        ["format"] = "plain",
        ["minSeverity"] = "Info",
    };

    public static ProcessingResult Run(IReadOnlyDictionary<string, string> config, string logPath)
    {
        var settings = new Dictionary<string, string>(DefaultConfig);
        foreach (var (key, value) in config)
        {
            settings[key] = value;
        }

        var services = new ServiceCollection().AddLogHub(settings, logPath);

        // Контейнер освобождается до возврата результата: приёмник закрыт, остаток буфера записан.
        using var provider = services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        return provider.GetRequiredService<LogHubApplication>().Run();
    }

    public static ProcessingResult Run(string configPath, string logPath) => Run(ConfigFile.Load(configPath), logPath);

    /// <summary>Точка входа программы: разбирает аргументы и печатает итог.</summary>
    public static int Run(string[] args, TextWriter output, TextWriter errors)
    {
        if (args.Length != 1)
        {
            errors.WriteLine("Использование: LogHub <файл лога> | LogHub --graph");
            return 1;
        }

        if (args[0] == "--graph")
        {
            ServiceGraphDemo.Print(output);
            return 0;
        }

        var result = Run("loghub.config", args[0]);
        output.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
        return 0;
    }
}
