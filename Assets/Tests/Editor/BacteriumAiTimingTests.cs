using NUnit.Framework;

public sealed class BacteriumAiTimingTests
{
    [Test]
    public void Expired_decision_timer_forces_decision()
    {
        Assert.IsTrue(BacteriumAiTiming.ShouldDecide(0f, true, true));
    }

    [Test]
    public void Enemy_appearance_or_disappearance_forces_decision()
    {
        Assert.IsTrue(BacteriumAiTiming.ShouldDecide(5f, false, true));
        Assert.IsTrue(BacteriumAiTiming.ShouldDecide(5f, true, false));
    }

    [Test]
    public void Unchanged_enemy_state_waits_for_timer()
    {
        Assert.IsFalse(BacteriumAiTiming.ShouldDecide(5f, true, true));
        Assert.IsFalse(BacteriumAiTiming.ShouldDecide(5f, false, false));
    }

    [Test]
    public void Invalid_target_forces_retarget()
    {
        Assert.IsTrue(BacteriumAiTiming.ShouldRetarget(0.5f, false));
    }

    [Test]
    public void Valid_target_waits_for_cache_timer()
    {
        Assert.IsFalse(BacteriumAiTiming.ShouldRetarget(0.5f, true));
    }
}
