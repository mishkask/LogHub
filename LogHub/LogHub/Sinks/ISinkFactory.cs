namespace LogHub.Sinks;

/// <summary>
/// Описывает один вид приёмника. Фабрики находятся автоматически,
/// поэтому новый приёмник добавляется только новыми файлами.
/// Реализации нужен конструктор без параметров.
/// </summary>
public interface ISinkFactory
{
    string Name { get; }

    ILogSink Open(IReadOnlyDictionary<string, string> settings);
}
