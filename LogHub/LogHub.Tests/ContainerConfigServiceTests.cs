using LogHub.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

/// <summary>
/// Каждый тест строит свой контейнер, поэтому получает новый экземпляр.
/// Общего состояния нет, и порядок тестов ни на что не влияет.
/// </summary>
[TestClass]
public sealed class ContainerConfigServiceTests
{
    private static ServiceProvider BuildContainer() =>
        new ServiceCollection()
            .AddSingleton<IConfigService>(new ConfigService(new Dictionary<string, string>()))
            .BuildServiceProvider();

    [TestMethod]
    public void ReturnsStoredValue()
    {
        using var container = BuildContainer();
        var config = container.GetRequiredService<IConfigService>();

        config.SetValue("sink", "file");

        Assert.AreEqual("file", config.GetValue("sink"));
    }

    [TestMethod]
    public void NewContainerHasNoSinkKey()
    {
        using var container = BuildContainer();

        Assert.ThrowsExactly<KeyNotFoundException>(
            () => container.GetRequiredService<IConfigService>().GetValue("sink"));
    }

    [TestMethod]
    public void SingletonLifetimeIsLimitedToOneContainer()
    {
        using var first = BuildContainer();
        using var second = BuildContainer();

        Assert.AreSame(first.GetRequiredService<IConfigService>(), first.GetRequiredService<IConfigService>());
        Assert.AreNotSame(first.GetRequiredService<IConfigService>(), second.GetRequiredService<IConfigService>());
    }
}
