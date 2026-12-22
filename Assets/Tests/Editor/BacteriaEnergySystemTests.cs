using NUnit.Framework;

public sealed class BacteriaEnergySystemTests
{
    [Test]
    public void Maintenance_cost_without_base_and_combat_terms()
    {
        float cost = BacteriaEnergySystem.MaintenanceCost(2f, 3f, 0f, 0f, 100f, 0f, 0f, 0f);

        Assert.AreEqual(1.97f, cost, 0.0001f);
    }

    [Test]
    public void Maintenance_cost_adds_base_and_combat_terms()
    {
        float cost = BacteriaEnergySystem.MaintenanceCost(2f, 3f, 5f, 5f, 100f, 1f, 0.01f, 0.01f);

        Assert.AreEqual(3.07f, cost, 0.0001f);
    }

    [Test]
    public void Division_cost_uses_chance_max_as_fraction()
    {
        Assert.AreEqual(3.2f, BacteriaEnergySystem.DivisionCost(0.04f), 0.0001f);
    }

    [Test]
    public void Preview_division_cost_clamps_negative_percent()
    {
        Assert.AreEqual(3.2f, BacteriaEnergySystem.PreviewDivisionCost(4f), 0.0001f);
        Assert.AreEqual(0f, BacteriaEnergySystem.PreviewDivisionCost(-1f), 0.0001f);
    }

    [Test]
    public void Division_chance_interpolates_exponentially_between_bounds()
    {
        Assert.AreEqual(0.01f, BacteriaEnergySystem.DivisionChance(0.01f, 0.07f, 0f), 0.0001f);
        Assert.AreEqual(0.07f, BacteriaEnergySystem.DivisionChance(0.01f, 0.07f, 1f), 0.0001f);
        Assert.AreEqual(0.0264575f, BacteriaEnergySystem.DivisionChance(0.01f, 0.07f, 0.5f), 0.0001f);
    }
}
