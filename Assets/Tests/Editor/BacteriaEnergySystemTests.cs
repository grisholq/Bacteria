using NUnit.Framework;

public sealed class BacteriaEnergySystemTests
{
    [Test]
    public void Maintenance_cost_without_base()
    {
        float cost = BacteriaEnergySystem.MaintenanceCost(2f, 3f, 120f, 0f);

        Assert.AreEqual(0.70550775f, cost, 0.0001f);
    }

    [Test]
    public void Maintenance_cost_adds_base()
    {
        float cost = BacteriaEnergySystem.MaintenanceCost(2f, 3f, 120f, 0.7f);

        Assert.AreEqual(0.91550775f, cost, 0.0001f);
    }

    [TestCase(0f, 0f, 0f, 0f)]
    [TestCase(2f, 0f, 0f, 0.64f)]
    [TestCase(4f, 0f, 0f, 1.810693f)]
    [TestCase(10f, 0f, 0f, 7.16f)]
    [TestCase(0f, 3f, 0f, 0.315f)]
    [TestCase(0f, 6f, 0f, 1.023516f)]
    [TestCase(0f, 15f, 0f, 4.86f)]
    [TestCase(0f, 0f, 120f, 1.396693f)]
    [TestCase(0f, 0f, 240f, 3.100911f)]
    [TestCase(0f, 0f, 600f, 8.90f)]
    public void Maintenance_components_match_balance(float speed, float radius, float capacity, float expected)
    {
        Assert.AreEqual(expected * 0.3f, BacteriaEnergySystem.MaintenanceCost(speed, radius, capacity, 0f), 0.0001f);
    }

    [TestCase(0.04f, 120f, 1.44f)]
    [TestCase(0.1f, 60f, 1.8f)]
    [TestCase(0.2f, 600f, 36f)]
    [TestCase(0f, 120f, 0f)]
    public void Division_cost_scales_with_capacity(float chance, float capacity, float expected)
    {
        Assert.AreEqual(expected, BacteriaEnergySystem.DivisionCost(chance, capacity), 0.0001f);
    }

    [TestCase(0f, 1f, 0f)]
    [TestCase(0.2f, 0.3f, 0f)]
    [TestCase(0.2f, 0.4f, 0f)]
    [TestCase(0.04f, 0.5f, 0.006667f)]
    [TestCase(0.10f, 0.75f, 0.058333f)]
    [TestCase(0.20f, 0.75f, 0.116667f)]
    [TestCase(0.04f, 1f, 0.04f)]
    [TestCase(0.20f, 1.1f, 0.20f)]
    public void Division_chance_grows_linearly_above_threshold(float max, float fraction, float expected)
    {
        Assert.AreEqual(expected, BacteriaEnergySystem.DivisionChance(max, fraction), 0.00001f);
    }
}
