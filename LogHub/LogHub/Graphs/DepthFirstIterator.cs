using System.Collections;

namespace LogHub.Graphs;

public sealed class DepthFirstIterator : IEnumerator<Node>
{
    private readonly Node? _start;
    private readonly Stack<Node> _pending = new();
    private readonly HashSet<Node> _visited = [];
    private Node? _current;

    public DepthFirstIterator(Node? start)
    {
        _start = start;
        Reset();
    }

    public Node Current => _current ?? throw new InvalidOperationException("Нет текущего элемента");

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        while (_pending.Count > 0)
        {
            var node = _pending.Pop();
            if (!_visited.Add(node))
            {
                continue;
            }

            for (var i = node.Dependencies.Count - 1; i >= 0; i--)
            {
                _pending.Push(node.Dependencies[i]);
            }

            _current = node;
            return true;
        }

        _current = null;
        return false;
    }

    public void Reset()
    {
        _pending.Clear();
        _visited.Clear();
        _current = null;
        if (_start is not null)
        {
            _pending.Push(_start);
        }
    }

    public void Dispose()
    {
        _pending.Clear();
        _visited.Clear();
        _current = null;
    }
}
