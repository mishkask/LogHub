using LogHub.Composition;
using LogHub.Composition.Sinks;
using LogHub.Configuration;
using LogHub.Sinks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class SinkRoutingTests
{
    private static readonly Type[] BuiltInFactories =
        [typeof(ConsoleSinkFactory), typeof(DatabaseSinkFactory), typeof(FileSinkFactory)];

    private static ConfigService Settings(string sink) => new(new Dictionary<string, string> { ["sink"] = sink });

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
        var factories = CompositionRoot.Discover(typeof(ISinkFactory)).ToList();

        CollectionAssert.IsSubsetOf(BuiltInFactories, factories);
    }
}
