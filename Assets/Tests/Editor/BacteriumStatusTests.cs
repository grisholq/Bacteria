using NUnit.Framework;

public sealed class BacteriumStatusTests
{
    [Test]
    public void Enemy_in_detection_and_attack_intent_means_attacking()
    {
        BacteriumStatus status = BacteriumStatusResolver.Resolve(
            isDividing: false, isDying: false,
            enemyVisible: true, wantsToAttack: true, wantsToFlee: false,
            postImpulseFleeTimerActive: false);

        Assert.AreEqual(BacteriumStatus.Attacking, status);
        Assert.AreEqual("Атакует", BacteriumStatusLabels.Get(status));
    }

    [Test]
    public void Post_impulse_timer_means_fleeing_even_with_attack_intent()
    {
        BacteriumStatus status = BacteriumStatusResolver.Resolve(
            isDividing: false, isDying: false,
            enemyVisible: true, wantsToAttack: true, wantsToFlee: false,
            postImpulseFleeTimerActive: true);

        Assert.AreEqual(BacteriumStatus.Fleeing, status);
    }

    [Test]
    public void Post_impulse_timer_means_fleeing_even_without_visible_enemy()
    {
        BacteriumStatus status = BacteriumStatusResolver.Resolve(
            isDividing: false, isDying: false,
            enemyVisible: false, wantsToAttack: true, wantsToFlee: false,
            postImpulseFleeTimerActive: true);

        Assert.AreEqual(BacteriumStatus.Fleeing, status);
        Assert.AreEqual("Убегает", BacteriumStatusLabels.Get(status));
    }

    [Test]
    public void Flee_decision_persists_without_visible_enemy_after_timer()
    {
        BacteriumStatus status = BacteriumStatusResolver.Resolve(
            isDividing: false, isDying: false,
            enemyVisible: false, wantsToAttack: false, wantsToFlee: true,
            postImpulseFleeTimerActive: false);

        Assert.AreEqual(BacteriumStatus.Fleeing, status);
        Assert.AreEqual("Убегает", BacteriumStatusLabels.Get(status));
    }

    [Test]
    public void Flee_decision_with_visible_enemy_means_fleeing()
    {
        BacteriumStatus status = BacteriumStatusResolver.Resolve(
            isDividing: false, isDying: false,
            enemyVisible: true, wantsToAttack: false, wantsToFlee: true,
            postImpulseFleeTimerActive: false);

        Assert.AreEqual(BacteriumStatus.Fleeing, status);
    }

    [Test]
    public void No_enemy_means_moving()
    {
        BacteriumStatus status = BacteriumStatusResolver.Resolve(
            isDividing: false, isDying: false,
            enemyVisible: false, wantsToAttack: false, wantsToFlee: false,
            postImpulseFleeTimerActive: false);

        Assert.AreEqual(BacteriumStatus.Moving, status);
        Assert.AreEqual("Двигается", BacteriumStatusLabels.Get(status));
    }

    [Test]
    public void Animation_states_take_priority_over_combat_state()
    {
        Assert.AreEqual(BacteriumStatus.Dividing, BacteriumStatusResolver.Resolve(true, false, true, true, false, true));
        Assert.AreEqual(BacteriumStatus.Dying, BacteriumStatusResolver.Resolve(false, true, true, true, false, true));
    }
}
