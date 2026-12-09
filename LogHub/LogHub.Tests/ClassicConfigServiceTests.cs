using LogHub.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

/// <summary>Экземпляр один на весь прогон, и сбросить его нечем.</summary>
[TestClass]
public sealed class ClassicConfigServiceTests
{
    [TestMethod]
    public void ReturnsStoredValue()
    {
        ClassicConfigService.Instance().SetValue("classic.sink", "file");

        Assert.AreEqual("file", ClassicConfigService.Instance().GetValue("classic.sink"));
    }

    [TestMethod]
    public void InstanceIsAlwaysTheSame() =>
        Assert.AreSame(ClassicConfigService.Instance(), ClassicConfigService.Instance());

    // Проходит в одиночку и падает в наборе: ReturnsStoredValue выполняется раньше
    // и оставляет ключ в общем экземпляре.
    [TestMethod]
    [Ignore("Намеренно проблемный: проходит в одиночку, падает после ReturnsStoredValue, потому что состояние синглтона общее для всех тестов")]
    public void NewServiceHasNoSinkKey() =>
        Assert.ThrowsExactly<KeyNotFoundException>(
            () => ClassicConfigService.Instance().GetValue("classic.sink"));
}
