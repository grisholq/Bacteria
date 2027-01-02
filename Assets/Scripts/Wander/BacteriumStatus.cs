public enum BacteriumStatus
{
    Moving,
    Attacking,
    Fleeing,
    Dividing,
    Dying
}

public static class BacteriumStatusResolver
{
    public static BacteriumStatus Resolve(
        bool isDividing,
        bool isDying,
        bool enemyVisible,
        bool wantsToAttack,
        bool wantsToFlee,
        bool postImpulseFleeTimerActive)
    {
        if (isDying) return BacteriumStatus.Dying;
        if (isDividing) return BacteriumStatus.Dividing;
        if (postImpulseFleeTimerActive || wantsToFlee) return BacteriumStatus.Fleeing;
        if (enemyVisible && wantsToAttack) return BacteriumStatus.Attacking;
        return BacteriumStatus.Moving;
    }
}

public static class BacteriumStatusLabels
{
    public static string Get(BacteriumStatus status)
    {
        switch (status)
        {
            case BacteriumStatus.Attacking: return "Атакует";
            case BacteriumStatus.Fleeing: return "Убегает";
            case BacteriumStatus.Dividing: return "Рождается";
            case BacteriumStatus.Dying: return "Умирает";
            default: return "Двигается";
        }
    }
}
