using LogHub.Importing;

namespace LogHub.Mediation;

/// <summary>
/// Импортёр, который можно приостановить сигналом посредника. Позицию в источнике запоминает,
/// поэтому после возобновления продолжает с того же места.
/// </summary>
public sealed class ThrottledImporter : ILogImporter, IColleague
{
    private readonly ILogImporter _inner;
    private IEnumerator<ImportItem>? _items;
    private bool _paused;

    public ThrottledImporter(ILogImporter inner, IPipelineMediator mediator)
    {
        _inner = inner;
        mediator.Register(this);
    }

    public IEnumerable<ImportItem> Import()
    {
        _items ??= _inner.Import().GetEnumerator();

        while (!_paused)
        {
            if (!_items.MoveNext())
            {
                _items.Dispose();
                _items = Enumerable.Empty<ImportItem>().GetEnumerator();
                yield break;
            }

            yield return _items.Current;
        }
    }

    public void Receive(PipelineSignal signal) => _paused = signal == PipelineSignal.Overloaded;
}
