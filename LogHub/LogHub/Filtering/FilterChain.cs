using LogHub.Core;

namespace LogHub.Filtering;

/// <summary>Собранная цепочка. Пустая цепочка пропускает всё.</summary>
public sealed class FilterChain
{
    private readonly FilterHandler? _head;

    public FilterChain(IEnumerable<FilterHandler> links)
    {
        FilterHandler? previous = null;

        foreach (var link in links)
        {
            if (previous is null)
            {
                _head = link;
            }
            else
            {
                previous.SetNext(link);
            }

            previous = link;
        }
    }

    public bool Accepts(LogRecord record) => _head?.Accepts(record) ?? true;
}
