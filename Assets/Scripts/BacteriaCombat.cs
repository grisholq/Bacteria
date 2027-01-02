using UnityEngine;

public class BacteriaCombat : IBacteriaCombat
{
    public event System.Action<Vector2, Vector2> Impact;
    private const float AttackDecisionInterval = 5f;
    private const int EnemyEnergyWeight = 3; // Enemies count 3x more than allies in attack decision

    public void DetermineAttackChance(Bacterium cell, SimulationRandom random)
    {
        if (cell.postImpulseFleeTimer > 0f) return;

        bool hasEnemy = cell.targetEnemy != null;
        bool decide = BacteriumAiTiming.ShouldDecide(cell.attackDecisionTimer, cell.attackDecisionHadEnemy, hasEnemy);
        float chance = 0f;
        if (decide)
        {
            if (hasEnemy)
            {
                float allies = 0f, enemies = 0f;
                foreach (var ally in cell.sight.allies) allies += ally.Value.energy;
                foreach (var enemy in cell.sight.enemies) enemies += enemy.Value.energy;
                float total = allies + EnemyEnergyWeight * enemies;
                chance = total > 0f ? Mathf.Clamp01(allies / total) : 0.5f;
            }
            cell.wantToAttack = hasEnemy && random.Value() < chance;
            cell.attackDecisionHadEnemy = hasEnemy;
            cell.attackDecisionTimer = AttackDecisionInterval;
        }

        // Pursuit can start or end between attack rolls.
        var threat = cell.wantToAttack ? null : NearestPursuer(cell);
        bool changed = threat != cell.Pursuer || cell.wantsToFlee != (threat != null);
        if (changed) cell.fleeTimer = 0f;
        cell.Pursuer = threat;
        cell.wantsToFlee = threat != null;
        if (decide || changed)
            GameLogger.LogDecision(cell, cell.wantToAttack ? "ATTACK" : cell.wantsToFlee ? "FLEE" : "FORAGE",
                decide ? $"chance={chance:P0}" : "pursuit_changed");
    }

    private static Bacterium NearestPursuer(Bacterium cell)
    {
        Bacterium nearest = null;
        float best = cell.EffectiveRadius * cell.EffectiveRadius;
        foreach (var candidate in cell.sight.enemies)
        {
            var enemy = candidate.Value;
            if (enemy == null || enemy.energy <= 0f || enemy.animState != Bacterium.AnimState.None ||
                !enemy.wantToAttack || enemy.targetEnemy != cell || enemy.postImpulseFleeTimer > 0f ||
                enemy.divisionSeparationTimer > 0f || !BacteriaMovement.IsValidEnemyTarget(enemy, cell)) continue;
            float distance = (enemy.pos - cell.pos).sqrMagnitude;
            if (distance >= best) continue;
            best = distance;
            nearest = enemy;
        }
        return nearest;
    }

    public const float ImpulseMagnitude = 2f * 1.25f;

    public const float DamageBase = 12.5f;
    public const float DamageSpread = 1f;
    // Near-equal energies: damage strongly reduced for both, ramping back to full at EqualEnergyRamp.
    public const float EqualEnergyDamageFactor = 0.6f;
    public const float EqualEnergyRamp = 0.5f;

    // Energy gap shifts the split (weaker takes more, stronger less); near-equal energies cut total damage.
    public static (float damageToCell, float damageToOther) CalculateDamage(float cellEnergy, float otherEnergy)
    {
        float maxEnergy = Mathf.Max(cellEnergy, otherEnergy);
        float relativeDiff = maxEnergy > 0f ? Mathf.Abs(cellEnergy - otherEnergy) / maxEnergy : 0f;
        float rampT = Mathf.Clamp01(relativeDiff / EqualEnergyRamp);
        float equalFactor = Mathf.Lerp(EqualEnergyDamageFactor, 1f, rampT * rampT);
        float weakDamage = DamageBase * (1f + DamageSpread * relativeDiff) * equalFactor;
        float strongDamage = DamageBase * (1f - DamageSpread * relativeDiff) * equalFactor;
        return cellEnergy >= otherEnergy
            ? (strongDamage, weakDamage)
            : (weakDamage, strongDamage);
    }

    public void HandleCollision(Bacterium cell, Collision2D collision, System.Action<Bacterium> startDeathAnimation, SimulationRandom random)
    {
        BacteriaPhysicsAgent otherAgent = collision.collider.GetComponent<BacteriaPhysicsAgent>();
        if (otherAgent == null || otherAgent.cell == null) return;

        Bacterium other = otherAgent.cell;
        if (other == cell || other.teamId == cell.teamId) return;
        if (cell.battleDamageCooldown > 0f || other.battleDamageCooldown > 0f) return;

        (float damageToCell, float damageToOther) = CalculateDamage(cell.energy, other.energy);

        cell.TakeDamage(damageToCell);
        other.TakeDamage(damageToOther);

        cell.battleDamageCooldown = 0.25f;
        other.battleDamageCooldown = 0.25f;
        // Both physics agents receive the same contact, including on sustained collisions.
        if (cell.damageFlashTimer <= 0f && other.damageFlashTimer <= 0f)
        {
            cell.damageFlashTimer = other.damageFlashTimer = 0.18f;
            cell.visualDamageFlashTimer = other.visualDamageFlashTimer = 0.18f;
            if (collision.contactCount > 0)
            {
                var contact = collision.GetContact(0);
                cell.impactNormal = contact.normal;
                other.impactNormal = -contact.normal;
                Impact?.Invoke(contact.point, contact.normal);
            }
        }

        Vector2 impulseDir = (cell.pos - other.pos).normalized;
        float impulseMagnitude = ImpulseMagnitude;
        if (cell.rb != null) cell.rb.linearVelocity = Vector2.zero;
        if (other.rb != null) other.rb.linearVelocity = Vector2.zero;
        if (cell.rb != null) cell.rb.AddForce(impulseDir * impulseMagnitude, ForceMode2D.Impulse);
        if (other.rb != null) other.rb.AddForce(-impulseDir * impulseMagnitude, ForceMode2D.Impulse);

        // Impulse is physical only: intentions stay. Fighters steer back at each other, fleers use the updated direction.
        cell.fleeDirection = impulseDir;
        other.fleeDirection = -impulseDir;
        cell.fleeTimer = 0f;
        other.fleeTimer = 0f;

        if (cell.energy <= 0f) startDeathAnimation(cell);
        if (other.energy <= 0f) startDeathAnimation(other);

        GameLogger.LogBattle(cell, other, damageToCell, damageToOther);
    }
}
