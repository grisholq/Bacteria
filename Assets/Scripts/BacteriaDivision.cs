using UnityEngine;
using System.Collections.Generic;

public class BacteriaDivision : IBacteriaDivision
{
    public const float DivisionAnimDuration = 0.5f;
    public const float DivisionFlyDistance = 0.4f;
    public const float DivisionSpeedRampDuration = 2f;
    public const float DivisionSeparationDuration = 0.25f;
    public const float DivisionSeparationImpulse = 2.5f;
    public const float DivisionEnergyToFoodFraction = 0.30f;
    public const float DivisionEnergyToDaughtersFraction = 0.70f;
    public const int DivisionFoodPieceCountMin = 2;
    public const int DivisionFoodPieceCountMax = 3;

    private readonly IBacteriaPhysics physics;
    private readonly BacteriaFoodSystem foodSystem;
    private readonly SimulationRandom random;

    public BacteriaDivision(IBacteriaPhysics physics, BacteriaFoodSystem foodSystem, SimulationRandom random)
    {
        this.physics = physics;
        this.foodSystem = foodSystem;
        this.random = random;
    }

    public static float DaughterEnergy(float energy, float cost) =>
        Mathf.Max(0f, energy - cost) * DivisionEnergyToDaughtersFraction * 0.5f;

    public void StartDivisionAnimation(Bacterium parent, List<Bacterium> allBacteria, Transform cellsRoot)
    {
        if (parent == null || parent.animState != Bacterium.AnimState.None) return;

        float cost = GetDivisionCost(parent);
        if (parent.energy <= cost)
        {
            parent.energy = 0f;
            return; // Caller handles death
        }
        float daughterEnergy = DaughterEnergy(parent.energy, cost);
        parent.energy -= cost;
        parent.ClearMutagen();

        float angle = random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        float totalEnergy = parent.energy;
        float divisionMemoryEnergy = totalEnergy * DivisionEnergyToFoodFraction * 0.5f;

        // Small physical offset so bodies don't overlap; physics impulse does the visible separation.
        float sep = 0.16f;
        Vector2 parentPos = (parent.rb != null ? parent.rb.position : parent.pos) - dir * sep;
        Vector2 childPos = parentPos + dir * (sep * 2f);

        Bacterium child = new Bacterium
        {
            pos = childPos,
            vel = dir * DivisionSeparationImpulse,
            energy = daughterEnergy,
            energyCapacity = parent.energyCapacity,
            speed = parent.speed,
            detectionRadius = parent.detectionRadius,
            age = 0f,
            baseColor = parent.baseColor,
            speciesId = parent.speciesId,
            isEnemy = parent.isEnemy,
            teamId = parent.teamId,
            wanderAngle = random.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = random.Range(3f, 8f),
            divisionMemoryEnergy = divisionMemoryEnergy,
            divisionSpeedRampTimer = DivisionSpeedRampDuration,
            divisionSeparationTimer = DivisionSeparationDuration,
            visualDivisionSpeedRampTimer = DivisionSpeedRampDuration,
            visualDivisionSeparationTimer = DivisionSeparationDuration,
            animState = Bacterium.AnimState.None,
            animTimer = 0f,
            visualAnimTimer = 0f,
            animScale = 1f,
            divisionChanceMax = parent.divisionChanceMax
        };

        physics.AttachBacteriumBody(child, childPos, cellsRoot, allBacteria, null);
        var parentAgent = parent.go != null ? parent.go.GetComponent<BacteriaPhysicsAgent>() : null;
        if (parentAgent != null) physics.SetCollisionHandler(child, parentAgent.sim);

        ApplyPostSplitState(parent, parentPos, -dir, daughterEnergy, divisionMemoryEnergy);

        if (child.rb != null) child.rb.linearVelocity = dir * DivisionSeparationImpulse;
        if (parent.rb != null)
        {
            parent.rb.position = parentPos;
            parent.rb.linearVelocity = -dir * DivisionSeparationImpulse;
        }

        allBacteria.Add(child);
        GameLogger.LogDivision(parent, child);
    }

    private static void ApplyPostSplitState(Bacterium cell, Vector2 pos, Vector2 dir, float energy, float memoryEnergy)
    {
        cell.pos = pos;
        cell.vel = dir * DivisionSeparationImpulse;
        cell.energy = energy;
        cell.divisionMemoryEnergy = memoryEnergy;
        cell.age = 0f;
        cell.animState = Bacterium.AnimState.None;
        cell.animTimer = 0f;
        cell.visualAnimTimer = 0f;
        cell.animScale = 1f;
        cell.animDirection = Vector2.zero;
        cell.divisionSpeedRampTimer = DivisionSpeedRampDuration;
        cell.divisionSeparationTimer = DivisionSeparationDuration;
        cell.visualDivisionSpeedRampTimer = DivisionSpeedRampDuration;
        cell.visualDivisionSeparationTimer = DivisionSeparationDuration;
        cell.attackDecisionTimer = 0f;
        cell.attackDecisionHadEnemy = false;
        cell.wantsToFlee = false;
        cell.fleeDirection = Vector2.zero;
        cell.fleeTimer = 0f;
        cell.postImpulseFleeTimer = 0f;
        cell.targetEnemy = null;
        cell.targetEnemyTimer = 0f;
        cell.wantToAttack = true;
    }

    public void FinalizeDivision(Bacterium parent, List<Bacterium> allBacteria, SimulationRandom random, Transform cellsRoot)
    {
        // Legacy no-op: division is physical/instant now.
    }

    public void UpdateDivisionAnimation(Bacterium cell, float deltaTime)
    {
        // Legacy no-op: division is physical/instant now.
    }

    public bool CanAffordDivision(Bacterium cell)
    {
        float cost = GetDivisionCost(cell);
        return cell.energy > cost;
    }

    public float GetDivisionCost(Bacterium cell)
    {
        return BacteriaEnergySystem.DivisionCost(cell.divisionChanceMax);
    }
}
