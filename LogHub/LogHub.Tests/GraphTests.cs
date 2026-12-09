using LogHub.Graphs;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class GraphTests
{
    private const string ExpectedPairs = "AA AB AC AD AE AF BB BD BE BF DD EE EF FF CC CF";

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
    public void DepthFirstOrderOnReferenceGraph()
    {
        var (graph, root) = Reference();

        Assert.AreEqual("ABDEFC", Names(graph.DepthFirst(root)));
    }

    [TestMethod]
    public void BreadthFirstOrderOnReferenceGraph()
    {
        var (graph, root) = Reference();

        Assert.AreEqual("ABCDEF", Names(graph.BreadthFirst(root)));
    }

    [TestMethod]
    public void ManualAndYieldIteratorsGiveSameSequence()
    {
        foreach (var graph in new[] { ServiceGraphDemo.Build().Graph, Reference().Graph })
        {
            foreach (var node in graph.Nodes)
            {
                Assert.AreEqual(Names(graph.DepthFirst(node)), Names(graph.DepthFirstManual(node)));
                Assert.AreEqual(Names(graph.BreadthFirst(node)), Names(graph.BreadthFirstManual(node)));
            }
        }
    }

    [TestMethod]
    public void NestedForeachFromAssignmentGivesCorrectPairs()
    {
        var (graph, root) = Reference();
        var pairs = new List<string>();

        // Тот же вид вызова, что в задании.
        foreach (var service in graph.DepthFirst(root))
        {
            foreach (var dependency in graph.BreadthFirst(service))
            {
                pairs.Add(service.Name + dependency.Name);
            }
        }

        Assert.AreEqual(ExpectedPairs, string.Join(' ', pairs));
    }

    [TestMethod]
    public void NestedForeachWorksWithManualIterators()
    {
        var (graph, root) = Reference();
        var pairs = new List<string>();

        // Один объект перечисления используется и снаружи, и внутри цикла.
        var outer = graph.DepthFirstManual(root);
        foreach (var service in outer)
        {
            foreach (var dependency in graph.BreadthFirstManual(service))
            {
                pairs.Add(service.Name + dependency.Name);
            }

            Assert.AreEqual(6, outer.Count());
        }

        Assert.AreEqual(ExpectedPairs, string.Join(' ', pairs));
    }

    [TestMethod]
    public void CycleDoesNotLoopForever()
    {
        var graph = new DependencyGraph();
        var a = graph.Add("A");
        var b = graph.Add("B");
        a.DependsOn(b);
        b.DependsOn(a, b);

        Assert.AreEqual("AB", Names(graph.DepthFirst(a)));
        Assert.AreEqual("AB", Names(graph.BreadthFirst(a)));
        Assert.AreEqual("AB", Names(graph.DepthFirstManual(a)));
        Assert.AreEqual("AB", Names(graph.BreadthFirstManual(a)));
    }

    [TestMethod]
    public void TraversalRejectsNodeOfAnotherGraph()
    {
        var stranger = new DependencyGraph().Add("X");
        var (graph, _) = Reference();

        // Ошибка возникает сразу при вызове, ещё до перечисления.
        Assert.ThrowsExactly<ArgumentException>(() => graph.DepthFirst(stranger));
        Assert.ThrowsExactly<ArgumentException>(() => graph.BreadthFirstManual(stranger));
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

        Assert.AreEqual("", Names(graph.DepthFirst(null)));
        Assert.AreEqual("", Names(graph.BreadthFirst(null)));
        Assert.AreEqual("", Names(graph.DepthFirstManual(null)));
        Assert.AreEqual("", Names(graph.BreadthFirstManual(null)));
        Assert.IsNull(graph.FindCycle());
    }

    [TestMethod]
    public void SingleVertexGraph()
    {
        var graph = new DependencyGraph();
        var node = graph.Add("A");

        Assert.AreEqual("A", Names(graph.DepthFirst(node)));
        Assert.AreEqual("A", Names(graph.BreadthFirst(node)));
        Assert.AreEqual("A", Names(graph.DepthFirstManual(node)));
        Assert.AreEqual("A", Names(graph.BreadthFirstManual(node)));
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
