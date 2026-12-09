using LogHub.Core;
using LogHub.Formatting;
using LogHub.Proxies;
using LogHub.Sinks.Database;
using LogHub.Sinks.TextFile;

namespace LogHub.Families;

/// <summary>Семейство эксплуатации: вывод в файл, хранилище в БД, компактный формат (одна запись — одна строка).</summary>
public sealed class ProductionFactory(TextWriter file, string connection) : ISystemFactory<IProductionFamily>
{
    public OutputPart<IProductionFamily> CreateOutput() => new(new FileSink(file));

    public StoragePart<IProductionFamily> CreateStorage() => new(new DatabaseRecordStore(connection));

    public FormatPart<IProductionFamily> CreateFormat() => new(new JsonLinesFormatter());
}

public sealed class InMemoryRecordStore : IRecordStore
{
    private readonly List<string> _texts = [];

    public int Count => _texts.Count;

    public IReadOnlyList<string> Texts => _texts;

    public void Save(LogRecord record, string text) => _texts.Add(text);
}

/// <summary>Хранилище в БД; соединение открывается при первой записи (виртуальный заместитель).</summary>
public sealed class DatabaseRecordStore(string connection) : IRecordStore, IDisposable
{
    private readonly LazySinkProxy _database = new(() => new DatabaseSink(new FakeDbConnection(connection)));

    public int Count { get; private set; }

    public void Save(LogRecord record, string text)
    {
        _database.Write(record, text);
        Count++;
    }

    public void Dispose() => _database.Dispose();
}
