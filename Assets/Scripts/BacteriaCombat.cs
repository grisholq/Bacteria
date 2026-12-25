using UnityEngine;
using System.Collections.Generic;

public class BacteriaCombat : IBacteriaCombat
{
    public event System.Action<Vector2, Vector2> Impact;
    private const float AttackDecisionInterval = 5f;
    private const int EnemyEnergyWeight = 3; // Enemies count 3x more than allies in attack decision

    public void DetermineAttackChance(Bacterium cell, Dictionary<int, List<Bacterium>> bacteriaByTeam, SimulationRandom random)
    {
        if (cell.postImpulseFleeTimer > 0f) return;

        bool hasEnemy = FindNearestEnemyInDetectionRadius(cell, bacteriaByTeam) != null;
        if (!BacteriumAiTiming.ShouldDecide(cell.attackDecisionTimer, cell.attackDecisionHadEnemy, hasEnemy))
            return;

        if (!hasEnemy)
        {
            cell.wantToAttack = false;
            cell.wantsToFlee = false;
            cell.attackDecisionHadEnemy = false;
            cell.attackDecisionTimer = AttackDecisionInterval;
            GameLogger.LogDecision(cell, "IDLE", "no_enemy_in_range");
            return;
        }

        float radiusSq = cell.detectionRadius * cell.detectionRadius;
        float allyEnergySum = 0f;
        float enemyEnergySum = 0f;

        foreach (KeyValuePair<int, List<Bacterium>> team in bacteriaByTeam)
        {
            bool isAllyTeam = team.Key == cell.teamId;
            List<Bacterium> members = team.Value;
            for (int i = 0; i < members.Count; i++)
            {
                Bacterium other = members[i];
                if (other == cell) continue;

                float distSq = (other.pos - cell.pos).sqrMagnitude;
                if (distSq >= radiusSq) continue;

                if (isAllyTeam)
                    allyEnergySum += other.energy;
                else
                    enemyEnergySum += other.energy;
            }
        }

        float denominator = allyEnergySum + EnemyEnergyWeight * enemyEnergySum;
        float attackChance = denominator > 0f ? allyEnergySum / denominator : 0.5f;
        attackChance = Mathf.Clamp01(attackChance);

        cell.wantToAttack = random.Value() < attackChance;
        cell.wantsToFlee = !cell.wantToAttack;
        if (cell.wantsToFlee) cell.fleeTimer = 0f; // first flee heading is picked immediately
        cell.attackDecisionHadEnemy = true;
        cell.attackDecisionTimer = AttackDecisionInterval;
        GameLogger.LogDecision(cell, cell.wantToAttack ? "ATTACK" : "FLEE", $"chance={attackChance:P0} allyE={allyEnergySum:F1} enemyE={enemyEnergySum:F1}");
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

    private Bacterium FindNearestEnemyInDetectionRadius(Bacterium cell, Dictionary<int, List<Bacterium>> bacteriaByTeam)
    {
        Bacterium nearest = null;
        float nearestDistSq = cell.detectionRadius * cell.detectionRadius;

        foreach (KeyValuePair<int, List<Bacterium>> team in bacteriaByTeam)
        {
            if (team.Key == cell.teamId) continue;
            List<Bacterium> opponents = team.Value;
            for (int i = 0; i < opponents.Count; i++)
            {
                Bacterium other = opponents[i];
                if (other == cell) continue;
                if (other.animState != Bacterium.AnimState.None) continue;

                float distSq = (other.pos - cell.pos).sqrMagnitude;
                if (distSq >= nearestDistSq) continue;

                nearestDistSq = distSq;
                nearest = other;
            }
        }
        return nearest;
    }
}
