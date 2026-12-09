using LogHub.Core;

namespace LogHub.Events;

/// <summary>Данные уведомления модели push: источник передаёт всё, что может понадобиться.</summary>
public sealed record RecordProcessed(LogRecord Record, string Text);

/// <summary>Push: подписчик получает данные в самом уведомлении.</summary>
public interface IPushObserver
{
    void OnProcessed(RecordProcessed notification);
}
