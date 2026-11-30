using LogHub.Configuration;

namespace LogHub.Sinks;

/// <summary>
/// Описывает один вид приёмника. Фабрики находятся автоматически,
/// поэтому новый приёмник добавляется только новыми файлами.
/// Зависимости фабрика получает через конструктор из контейнера.
/// </summary>
public interface ISinkFactory
{
    string Name { get; }

    ILogSink Open(IConfigService config);
}
