public static class BacteriumAiTiming
{
    public static bool ShouldDecide(float decisionTimer, bool hadEnemy, bool hasEnemy)
    {
        return decisionTimer <= 0f || hadEnemy != hasEnemy;
    }

    public static bool ShouldRetarget(float targetTimer, bool targetValid)
    {
        return targetTimer <= 0f || !targetValid;
    }
}
