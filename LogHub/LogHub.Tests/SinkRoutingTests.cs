using LogHub.Composition;
using LogHub.Sinks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class SinkRoutingTests
{
    private static readonly string[] BuiltInSinks = ["console", "database", "file"];

    private static Dictionary<string, string> Settings(string sink) => new() { ["sink"] = sink };

    [TestMethod]
    public void CatalogOpensSinkNamedInSettings()
    {
        var first = new RecordingSink();
        var second = new RecordingSink();
        var catalog = new SinkCatalog([new StubSinkFactory("a", first), new StubSinkFactory("b", second)]);

        Assert.AreSame(second, catalog.Open(Settings("b")));
        Assert.AreSame(first, catalog.Open(Settings("a")));
    }

    [TestMethod]
    public void CatalogRejectsUnknownSink()
    {
        var catalog = new SinkCatalog([]);

        var error = Assert.ThrowsExactly<NotSupportedException>(() => catalog.Open(Settings("telegram")));

        Assert.AreEqual("Приёмник 'telegram' не поддерживается", error.Message);
    }

    [TestMethod]
    public void DiscoveryFindsAllBuiltInSinks()
    {
        var names = CompositionRoot.DiscoverSinks().Select(factory => factory.Name).ToList();

        CollectionAssert.IsSubsetOf(BuiltInSinks, names);
    }
}
