using NUnit.Framework;

public sealed class BuildVersionTests
{
    [TestCase("0.1.0", "0.1.1")]
    [TestCase("0.1.9", "0.1.10")]
    [TestCase("1.2", "1.2.1")]
    [TestCase("2", "2.0.1")]
    [TestCase("", "0.0.1")]
    [TestCase(null, "0.0.1")]
    [TestCase("abc", "0.0.1")]
    public void NextVersion_bumps_patch(string current, string expected) =>
        Assert.AreEqual(expected, BuildVersion.NextVersion(current));
}
