using LogHub.Core;
using LogHub.Formatting;
using LogHub.Sinks;

namespace LogHub.Families;

/// <summary>Хранилище записей — второй продукт семейства.</summary>
public interface IRecordStore
{
    int Count { get; }

    void Save(LogRecord record, string text);
}

// Метки семейств. Тип-параметр делает семейство частью типа продукта.
public interface IDevelopmentFamily;

public interface IProductionFamily;

/// <summary>
/// Продукты помечены семейством. Конструкторы внутренние: создать «вывод семейства Development»
/// можно только через фабрику этого семейства.
/// </summary>
public sealed class OutputPart<TFamily>
{
    internal OutputPart(ILogSink sink) => Sink = sink;

    public ILogSink Sink { get; }
}

public sealed class StoragePart<TFamily>
{
    internal StoragePart(IRecordStore store) => Store = store;

    public IRecordStore Store { get; }
}

public sealed class FormatPart<TFamily>
{
    internal FormatPart(ILogFormatter formatter) => Formatter = formatter;

    public ILogFormatter Formatter { get; }
}
