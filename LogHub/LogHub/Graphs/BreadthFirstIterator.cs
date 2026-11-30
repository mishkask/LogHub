using System.Collections;

namespace LogHub.Graphs;

public sealed class BreadthFirstIterator : IEnumerator<Node>
{
    private readonly Node? _start;
    private readonly Queue<Node> _pending = new();
    private readonly HashSet<Node> _visited = [];
    private Node? _current;

    public BreadthFirstIterator(Node? start)
    {
        _start = start;
        Reset();
    }

    public Node Current => _current ?? throw new InvalidOperationException("Нет текущего элемента");

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (_pending.Count == 0)
        {
            _current = null;
            return false;
        }

        _current = _pending.Dequeue();
        foreach (var next in _current.Dependencies)
        {
            if (_visited.Add(next))
            {
                _pending.Enqueue(next);
            }
        }

        return true;
    }

    public void Reset()
    {
        _pending.Clear();
        _visited.Clear();
        _current = null;
        if (_start is not null)
        {
            _visited.Add(_start);
            _pending.Enqueue(_start);
        }
    }

    public void Dispose()
    {
        _pending.Clear();
        _visited.Clear();
        _current = null;
    }
}
