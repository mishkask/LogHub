using LogHub.Core;

namespace LogHub.Families;

/// <summary>Абстрактная фабрика: набор согласованных продуктов одного семейства.</summary>
public interface ISystemFactory<TFamily>
{
    OutputPart<TFamily> CreateOutput();

    StoragePart<TFamily> CreateStorage();

    FormatPart<TFamily> CreateFormat();
}

/// <summary>
/// Система из трёх частей одного семейства. Сборка частей разных семейств не компилируется:
/// LogSystem&lt;IDevelopmentFamily&gt; не принимает OutputPart&lt;IProductionFamily&gt;.
/// </summary>
public sealed class LogSystem<TFamily>(
    OutputPart<TFamily> output, StoragePart<TFamily> storage, FormatPart<TFamily> format)
{
    public OutputPart<TFamily> Output { get; } = output;

    public StoragePart<TFamily> Storage { get; } = storage;

    public FormatPart<TFamily> Format { get; } = format;

    public void Write(LogRecord record)
    {
        var text = Format.Formatter.Format(record);
        Output.Sink.Write(record, text);
        Storage.Store.Save(record, text);
    }
}

public static class LogSystem
{
    /// <summary>Собирает систему из продуктов одной фабрики, то есть одного семейства.</summary>
    public static LogSystem<TFamily> From<TFamily>(ISystemFactory<TFamily> factory) =>
        new(factory.CreateOutput(), factory.CreateStorage(), factory.CreateFormat());
}
