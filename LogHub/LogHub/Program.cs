using LogHub.Composition;
using LogHub.Configuration;

if (args.Length != 1)
{
    Console.Error.WriteLine("Использование: LogHub <файл лога>");
    return 1;
}

CompositionRoot.Run(ConfigFile.Load("loghub.config"), args[0]);
return 0;
