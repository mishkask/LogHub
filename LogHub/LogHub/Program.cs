using LogHub.Composition;
using LogHub.Configuration;
using LogHub.Graphs;
using LogHub.Processing;
using Microsoft.Extensions.DependencyInjection;

if (args.Length != 1)
{
    Console.Error.WriteLine("Использование: LogHub <файл лога> | LogHub --graph");
    return 1;
}

if (args[0] == "--graph")
{
    ServiceGraphDemo.Print(Console.Out);
    return 0;
}

var services = new ServiceCollection().AddLogHub(ConfigFile.Load("loghub.config"), args[0]);

ProcessingResult result;
using (var provider = services.BuildServiceProvider(
           new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }))
{
    // Единственное обращение к IServiceProvider.
    result = provider.GetRequiredService<LogHubApplication>().Run();
}

// Итог печатается после освобождения контейнера, то есть после закрытия приёмника.
Console.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
return 0;
