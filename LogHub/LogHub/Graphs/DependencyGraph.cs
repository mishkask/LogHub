namespace LogHub.Graphs;

/// <summary>
/// Граф не является итератором: каждый обход возвращает новое перечисление
/// со своим состоянием, поэтому обходы можно вкладывать друг в друга.
/// </summary>
public sealed class DependencyGraph
{
    private readonly List<Node> _nodes = [];

    public IReadOnlyList<Node> Nodes => _nodes;

    public Node Add(string name)
    {
        var node = new Node(name);
        _nodes.Add(node);
        return node;
    }

    /// <summary>Обход в глубину, реализация через yield return.</summary>
    public static IEnumerable<Node> DepthFirst(Node? start)
    {
        if (start is null)
        {
            yield break;
        }

        var visited = new HashSet<Node>();
        var pending = new Stack<Node>();
        pending.Push(start);

        while (pending.Count > 0)
        {
            var node = pending.Pop();
            if (!visited.Add(node))
            {
                continue;
            }

            yield return node;

            // В стек кладём с конца, чтобы первой обойти первую зависимость.
            for (var i = node.Dependencies.Count - 1; i >= 0; i--)
            {
                pending.Push(node.Dependencies[i]);
            }
        }
    }

    /// <summary>Обход в ширину, реализация через yield return.</summary>
    public static IEnumerable<Node> BreadthFirst(Node? start)
    {
        if (start is null)
        {
            yield break;
        }

        var visited = new HashSet<Node> { start };
        var pending = new Queue<Node>();
        pending.Enqueue(start);

        while (pending.Count > 0)
        {
            var node = pending.Dequeue();
            yield return node;

            foreach (var next in node.Dependencies)
            {
                if (visited.Add(next))
                {
                    pending.Enqueue(next);
                }
            }
        }
    }

    /// <returns>Путь цикла с повтором первой вершины в конце или null.</returns>
    public IReadOnlyList<Node>? FindCycle()
    {
        var finished = new HashSet<Node>();
        var path = new List<Node>();

        foreach (var node in _nodes)
        {
            if (Visit(node, path, finished) is { } cycle)
            {
                return cycle;
            }
        }

        return null;
    }

    private static List<Node>? Visit(Node node, List<Node> path, HashSet<Node> finished)
    {
        var index = path.IndexOf(node);
        if (index >= 0)
        {
            return [.. path.Skip(index), node];
        }

        if (finished.Contains(node))
        {
            return null;
        }

        path.Add(node);
        foreach (var next in node.Dependencies)
        {
            if (Visit(next, path, finished) is { } cycle)
            {
                return cycle;
            }
        }

        path.RemoveAt(path.Count - 1);
        finished.Add(node);
        return null;
    }
}
