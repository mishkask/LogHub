using LogHub.Core;

namespace LogHub.Events;

/// <summary>То, что подписчик модели pull может спросить у источника.</summary>
public interface IProcessingState
{
    int Processed { get; }

    LogRecord? Last { get; }
}

/// <summary>Pull: уведомление сообщает лишь о факте изменения, нужное подписчик забирает сам.</summary>
public interface IPullObserver
{
    void OnChanged(IProcessingState state);
}
