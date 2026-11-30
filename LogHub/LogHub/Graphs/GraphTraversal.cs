using System.Collections;

namespace LogHub.Graphs;

/// <summary>Перечисление поверх написанного вручную итератора.</summary>
public sealed class GraphTraversal(Func<IEnumerator<Node>> createIterator) : IEnumerable<Node>
{
    public static GraphTraversal DepthFirst(Node? start) => new(() => new DepthFirstIterator(start));

    public static GraphTraversal BreadthFirst(Node? start) => new(() => new BreadthFirstIterator(start));

    public IEnumerator<Node> GetEnumerator() => createIterator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
