using LogHub.Graphs;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class GraphTests
{
    // Эталонный граф: A -> B, C; B -> D, E; C -> F; E -> F.
    private static (DependencyGraph Graph, Node Root) Reference()
    {
        var graph = new DependencyGraph();
        var a = graph.Add("A");
        var b = graph.Add("B");
        var c = graph.Add("C");
        var d = graph.Add("D");
        var e = graph.Add("E");
        var f = graph.Add("F");
        a.DependsOn(b, c);
        b.DependsOn(d, e);
        c.DependsOn(f);
        e.DependsOn(f);
        return (graph, a);
    }

    private static string Names(IEnumerable<Node> nodes) => string.Concat(nodes.Select(node => node.Name));

    [TestMethod]
    public void DepthFirstOrderOnReferenceGraph() =>
        Assert.AreEqual("ABDEFC", Names(DependencyGraph.DepthFirst(Reference().Root)));

    [TestMethod]
    public void BreadthFirstOrderOnReferenceGraph() =>
        Assert.AreEqual("ABCDEF", Names(DependencyGraph.BreadthFirst(Reference().Root)));

    [TestMethod]
    public void ManualAndYieldIteratorsGiveSameSequence()
    {
        var (graph, _) = ServiceGraphDemo.Build();

        foreach (var node in graph.Nodes.Concat(Reference().Graph.Nodes))
        {
            Assert.AreEqual(Names(DependencyGraph.DepthFirst(node)), Names(GraphTraversal.DepthFirst(node)));
            Assert.AreEqual(Names(DependencyGraph.BreadthFirst(node)), Names(GraphTraversal.BreadthFirst(node)));
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void NestedForeachGivesCorrectPairs(bool manual)
    {
        Func<Node, IEnumerable<Node>> depth = manual ? GraphTraversal.DepthFirst : DependencyGraph.DepthFirst;
        Func<Node, IEnumerable<Node>> breadth = manual ? GraphTraversal.BreadthFirst : DependencyGraph.BreadthFirst;
        var pairs = new List<string>();

        // Один и тот же объект перечисления используется и снаружи, и внутри.
        var outer = depth(Reference().Root);
        foreach (var service in outer)
        {
            foreach (var dependency in breadth(service))
            {
                pairs.Add(service.Name + dependency.Name);
            }

            Assert.AreEqual(6, outer.Count());
        }

        Assert.AreEqual(
            "AA AB AC AD AE AF BB BD BE BF DD EE EF FF CC CF", string.Join(' ', pairs));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CycleDoesNotLoopForever(bool manual)
    {
        var graph = new DependencyGraph();
        var a = graph.Add("A");
        var b = graph.Add("B");
        a.DependsOn(b);
        b.DependsOn(a, b);

        Assert.AreEqual("AB", Names(manual ? GraphTraversal.DepthFirst(a) : DependencyGraph.DepthFirst(a)));
        Assert.AreEqual("AB", Names(manual ? GraphTraversal.BreadthFirst(a) : DependencyGraph.BreadthFirst(a)));
    }

    [TestMethod]
    public void FindCycleReturnsPath()
    {
        var (graph, _) = ServiceGraphDemo.Build();

        var cycle = graph.FindCycle();

        Assert.IsNotNull(cycle);
        Assert.AreEqual("Sink>Alerts>Notifier>Sink", string.Join('>', cycle));
    }

    [TestMethod]
    public void AcyclicGraphHasNoCycle() => Assert.IsNull(Reference().Graph.FindCycle());

    [TestMethod]
    public void EmptyGraphGivesEmptyTraversals()
    {
        var graph = new DependencyGraph();
        var start = graph.Nodes.Count > 0 ? graph.Nodes[0] : null;

        Assert.AreEqual("", Names(DependencyGraph.DepthFirst(start)));
        Assert.AreEqual("", Names(DependencyGraph.BreadthFirst(start)));
        Assert.AreEqual("", Names(GraphTraversal.DepthFirst(start)));
        Assert.AreEqual("", Names(GraphTraversal.BreadthFirst(start)));
        Assert.IsNull(graph.FindCycle());
    }

    [TestMethod]
    public void SingleVertexGraph()
    {
        var node = new DependencyGraph().Add("A");

        Assert.AreEqual("A", Names(DependencyGraph.DepthFirst(node)));
        Assert.AreEqual("A", Names(DependencyGraph.BreadthFirst(node)));
        Assert.AreEqual("A", Names(GraphTraversal.DepthFirst(node)));
        Assert.AreEqual("A", Names(GraphTraversal.BreadthFirst(node)));
    }

    [TestMethod]
    public void ManualIteratorSupportsReset()
    {
        using var iterator = new DepthFirstIterator(Reference().Root);
        Assert.IsTrue(iterator.MoveNext());
        Assert.IsTrue(iterator.MoveNext());

        iterator.Reset();

        Assert.ThrowsExactly<InvalidOperationException>(() => iterator.Current);
        Assert.IsTrue(iterator.MoveNext());
        Assert.AreEqual("A", iterator.Current.Name);
    }
}
