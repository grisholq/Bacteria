using UnityEngine;
using System.Collections.Generic;

public class BacteriaCombat : IBacteriaCombat
{
    public event System.Action<Vector2, Vector2> Impact;
    private const float AttackDecisionInterval = 5f;
    private const int EnemyEnergyWeight = 3; // Enemies count 3x more than allies in attack decision

    public void DetermineAttackChance(Bacterium cell, List<Bacterium> allBacteria, SimulationRandom random)
    {
        if (cell.postImpulseFleeTimer > 0f) return;

        bool hasEnemy = FindNearestEnemyInDetectionRadius(cell, allBacteria) != null;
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

        float allyEnergySum = 0f;
        float enemyEnergySum = 0f;
        float radiusSq = cell.detectionRadius * cell.detectionRadius;

        for (int i = 0; i < allBacteria.Count; i++)
        {
            Bacterium other = allBacteria[i];
            if (other == cell) continue;

            float distSq = (other.pos - cell.pos).sqrMagnitude;
            if (distSq >= radiusSq) continue;

            if (other.teamId == cell.teamId)
                allyEnergySum += other.energy;
            else
                enemyEnergySum += other.energy;
        }

        float denominator = allyEnergySum + EnemyEnergyWeight * enemyEnergySum;
        float attackChance = denominator > 0f ? allyEnergySum / denominator : 0.5f;
        attackChance = Mathf.Clamp01(attackChance);

        cell.wantToAttack = random.Value() < attackChance;
        cell.wantsToFlee = !cell.wantToAttack;
        cell.attackDecisionHadEnemy = true;
        cell.attackDecisionTimer = AttackDecisionInterval;
        GameLogger.LogDecision(cell, cell.wantToAttack ? "ATTACK" : "FLEE", $"chance={attackChance:P0} allyE={allyEnergySum:F1} enemyE={enemyEnergySum:F1}");
    }

    public float CalculateDamage(float attack, float defense)
    {
        return Mathf.Max(1f, attack - defense);
    }

    public void HandleCollision(Bacterium cell, Collision2D collision, System.Action<Bacterium> startDeathAnimation, SimulationRandom random)
    {
        BacteriaPhysicsAgent otherAgent = collision.collider.GetComponent<BacteriaPhysicsAgent>();
        if (otherAgent == null || otherAgent.cell == null) return;

        Bacterium other = otherAgent.cell;
        if (other == cell || other.teamId == cell.teamId) return;

        float damageToCell = CalculateDamage(cell.attack, other.defense);
        float damageToOther = CalculateDamage(other.attack, cell.defense);

        cell.energy -= damageToCell;
        other.energy -= damageToOther;

        cell.battleDamageCooldown = 0.25f;
        other.battleDamageCooldown = 0.25f;
        // Both physics agents receive the same contact, including on sustained collisions.
        if (cell.damageFlashTimer <= 0f && other.damageFlashTimer <= 0f)
        {
            cell.damageFlashTimer = other.damageFlashTimer = 0.18f;
            if (collision.contactCount > 0)
            {
                var contact = collision.GetContact(0);
                cell.impactNormal = contact.normal;
                other.impactNormal = -contact.normal;
                Impact?.Invoke(contact.point, contact.normal);
            }
        }

        Vector2 impulseDir = (cell.pos - other.pos).normalized;
        float impulseMagnitude = 2f;
        if (cell.rb != null) cell.rb.AddForce(impulseDir * impulseMagnitude, ForceMode2D.Impulse);
        if (other.rb != null) other.rb.AddForce(-impulseDir * impulseMagnitude, ForceMode2D.Impulse);

        cell.postImpulseFleeTimer = 1f;
        other.postImpulseFleeTimer = 1f;
        cell.fleeDirection = impulseDir;
        other.fleeDirection = -impulseDir;
        cell.wantsToFlee = true;
        other.wantsToFlee = true;
        cell.wantToAttack = false;
        other.wantToAttack = false;

        if (cell.energy <= 0f) startDeathAnimation(cell);
        if (other.energy <= 0f) startDeathAnimation(other);

        GameLogger.LogBattle(cell, other, damageToCell, damageToOther);
    }

    private Bacterium FindNearestEnemyInDetectionRadius(Bacterium cell, List<Bacterium> allBacteria)
    {
        Bacterium nearest = null;
        float nearestDistSq = cell.detectionRadius * cell.detectionRadius;

        for (int i = 0; i < allBacteria.Count; i++)
        {
            Bacterium other = allBacteria[i];
            if (other == cell) continue;
            if (other.teamId == cell.teamId) continue;
            if (other.animState != Bacterium.AnimState.None) continue;

            float distSq = (other.pos - cell.pos).sqrMagnitude;
            if (distSq >= nearestDistSq) continue;

            nearestDistSq = distSq;
            nearest = other;
        }
        return nearest;
    }
}
