using LogHub.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

/// <summary>Lazy делает создание безопасным, но состояние всё равно общее.</summary>
[TestClass]
public sealed class LazyConfigServiceTests
{
    [TestMethod]
    public void ReturnsStoredValue()
    {
        // Уникальный ключ обходит общее состояние, но не устраняет его.
        var key = Guid.NewGuid().ToString();

        LazyConfigService.Instance().SetValue(key, "value");

        Assert.AreEqual("value", LazyConfigService.Instance().GetValue(key));
    }

    [TestMethod]
    public void InstanceIsAlwaysTheSame() =>
        Assert.AreSame(LazyConfigService.Instance(), LazyConfigService.Instance());

    [TestMethod]
    public void ThrowsForUnknownKey() =>
        Assert.ThrowsExactly<KeyNotFoundException>(
            () => LazyConfigService.Instance().GetValue(Guid.NewGuid().ToString()));
}
