using LogHub.Formatting;
using LogHub.Sinks.ConsoleOutput;

namespace LogHub.Families;

/// <summary>Семейство разработки: вывод в консоль, хранилище в памяти, подробный формат.</summary>
public sealed class DevelopmentFactory : ISystemFactory<IDevelopmentFamily>
{
    public OutputPart<IDevelopmentFamily> CreateOutput() => new(new ConsoleSink());

    public StoragePart<IDevelopmentFamily> CreateStorage() => new(new InMemoryRecordStore());

    public FormatPart<IDevelopmentFamily> CreateFormat() => new(new PlainFormatter());
}
