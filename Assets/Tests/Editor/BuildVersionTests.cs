using NUnit.Framework;

public sealed class BuildVersionTests
{
    [TestCase("0.1.12", "0.1.12.1")]
    [TestCase("0.1.12.1", "0.1.12.2")]
    [TestCase("0.1.12.19", "0.1.12.20")]
    [TestCase("0.1.12.20", "0.2.1.1")]
    [TestCase("0.1.10.20", "0.2.1.1")]
    [TestCase("0.10.10.20", "1.1.1.1")]
    [TestCase("10.10.10.20", "0.1.1.1")]
    [TestCase("0.1.0", "0.1.1.1")]
    [TestCase("", "0.1.1.1")]
    [TestCase(null, "0.1.1.1")]
    [TestCase("abc", "0.1.1.1")]
    public void NextVersion_bumps_last_with_carry(string current, string expected) =>
        Assert.AreEqual(expected, BuildVersion.NextVersion(current));
}
