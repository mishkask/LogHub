using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class SkeletonTest
{
    [TestMethod]
    public void TestProjectReferencesApplication() =>
        Assert.AreEqual("LogHub", ApplicationInfo.Name);
}
