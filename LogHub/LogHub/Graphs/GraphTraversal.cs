using System.Collections;

namespace LogHub.Graphs;

/// <summary>
/// Перечисление поверх написанного вручную итератора. Каждый вызов GetEnumerator
/// создаёт новый итератор со своим состоянием.
/// </summary>
public sealed class GraphTraversal(Func<IEnumerator<Node>> createIterator) : IEnumerable<Node>
{
    public IEnumerator<Node> GetEnumerator() => createIterator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
