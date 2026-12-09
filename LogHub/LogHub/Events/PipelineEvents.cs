using System.Diagnostics.CodeAnalysis;
using LogHub.Core;

namespace LogHub.Events;

/// <summary>Сбой подписчика: кто и с каким исключением. Остальные подписчики при этом уведомлены.</summary>
public sealed record ObserverFailure(object Observer, Exception Error);

/// <summary>
/// Источник событий конвейера (Наблюдатель). Поддерживает обе модели: push и pull.
/// Подписка возвращает IDisposable, поэтому отписка — это Dispose, а забытая подписка не остаётся
/// в списке навсегда, если подписчик управляет её временем жизни.
/// </summary>
public sealed class PipelineEvents : IProcessingState
{
    private readonly List<IPushObserver> _push = [];
    private readonly List<IPullObserver> _pull = [];
    private readonly List<ObserverFailure> _failures = [];

    public int Processed { get; private set; }

    public LogRecord? Last { get; private set; }

    public IReadOnlyList<ObserverFailure> Failures => _failures;

    public IDisposable Subscribe(IPushObserver observer) => Add(_push, observer);

    public IDisposable Subscribe(IPullObserver observer) => Add(_pull, observer);

    public void Publish(LogRecord record, string text)
    {
        Processed++;
        Last = record;

        var notification = new RecordProcessed(record, text);

        // Обход по копии: подписчик может отписаться прямо во время уведомления.
        foreach (var observer in _push.ToArray())
        {
            Guard(observer, () => observer.OnProcessed(notification));
        }

        foreach (var observer in _pull.ToArray())
        {
            Guard(observer, () => observer.OnChanged(this));
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Сбой одного подписчика не должен мешать остальным; он сохраняется в Failures.")]
    private void Guard(object observer, Action notify)
    {
        try
        {
            notify();
        }
        catch (Exception error)
        {
            _failures.Add(new ObserverFailure(observer, error));
        }
    }

    private static Subscription<T> Add<T>(List<T> list, T observer)
    {
        list.Add(observer);
        return new Subscription<T>(list, observer);
    }

    private sealed class Subscription<T>(List<T> list, T observer) : IDisposable
    {
        public void Dispose() => list.Remove(observer);
    }
}
