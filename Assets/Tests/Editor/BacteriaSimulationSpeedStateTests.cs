using NUnit.Framework;

public sealed class BacteriaSimulationSpeedStateTests
{
    [Test]
    public void Speed_options_include_half_and_originals()
    {
        CollectionAssert.AreEqual(new[] { 0.25f, 0.5f, 1f, 2f, 3f }, BacteriaSimulationSpeedState.Multipliers);
        CollectionAssert.AreEqual(new[] { "0.25×", "0.5×", "1×", "2×", "3×" }, BacteriaSimulationSpeedState.Labels);
    }

    [Test]
    public void SetSpeed_half_applies_half_time_scale()
    {
        var state = new BacteriaSimulationSpeedState();
        state.SetSpeed(0.5f);

        Assert.AreEqual(0.5f, state.Multiplier);
        Assert.AreEqual(0.5f, state.TimeScale);
        Assert.IsFalse(state.Paused);
    }

    [Test]
    public void TogglePause_sets_time_scale_zero_and_resumes_previous_speed()
    {
        var state = new BacteriaSimulationSpeedState();
        state.SetSpeed(2f);

        state.TogglePause();
        Assert.IsTrue(state.Paused);
        Assert.AreEqual(0f, state.TimeScale);
        Assert.AreEqual(2f, state.Multiplier);

        state.TogglePause();
        Assert.IsFalse(state.Paused);
        Assert.AreEqual(2f, state.TimeScale);
    }

    [Test]
    public void SetSpeed_while_paused_resumes_at_chosen_speed()
    {
        var state = new BacteriaSimulationSpeedState();
        state.TogglePause();
        state.SetSpeed(0.5f);

        Assert.IsFalse(state.Paused);
        Assert.AreEqual(0.5f, state.TimeScale);
    }

    [Test]
    public void Reset_restores_normal_speed_and_unpauses()
    {
        var state = new BacteriaSimulationSpeedState();
        state.SetSpeed(3f);
        state.TogglePause();

        state.Reset();

        Assert.IsFalse(state.Paused);
        Assert.AreEqual(1f, state.Multiplier);
        Assert.AreEqual(1f, state.TimeScale);
    }
}
