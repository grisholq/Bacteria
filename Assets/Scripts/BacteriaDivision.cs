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
    private Vector2 playerMutations = SimulationSettings.DefaultMutations / 100f;
    private Vector2 enemyMutations = SimulationSettings.DefaultMutations / 100f;

    public void SetMutationRanges(Vector2 playerPercent, Vector2 enemyPercent)
    {
        playerMutations = playerPercent / 100f;
        enemyMutations = enemyPercent / 100f;
    }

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

        if (!CanAffordDivision(parent)) return;
        float cost = GetDivisionCost(parent);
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

        var child = physics.RentBacterium();
        child.Initialize(childPos, parent.teamId, parent.isEnemy, parent.speciesId, parent.baseColor,
            parent.speed, parent.energyCapacity, parent.detectionRadius, parent.divisionChanceMax,
            random.Range(0f, 360f) * Mathf.Deg2Rad, random.Range(3f, 8f));
        ApplyPostSplitState(child, childPos, dir, daughterEnergy, divisionMemoryEnergy);

        physics.AttachBacteriumBody(child, childPos, cellsRoot, allBacteria,
            parent.agent != null ? parent.agent.sim : null);

        ApplyPostSplitState(parent, parentPos, -dir, daughterEnergy, divisionMemoryEnergy);

        if (parent.rb != null)
        {
            parent.rb.position = parentPos;
            parent.rb.linearVelocity = -dir * DivisionSeparationImpulse;
        }

        allBacteria.Add(child);
        GameLogger.LogDivision(parent, child);
    }

    private void ApplyPostSplitState(Bacterium cell, Vector2 pos, Vector2 dir, float energy, float memoryEnergy)
    {
        cell.MutateInheritedTraits(random, cell.teamId == 0 ? playerMutations : enemyMutations);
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
        cell.sight.Reset();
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

    public bool CanAffordDivision(Bacterium cell) => cell.CanDivide;

    public float GetDivisionCost(Bacterium cell) => cell.DivisionCost;
}
