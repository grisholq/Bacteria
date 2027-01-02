using UnityEngine;
using System.Collections.Generic;

public class BacteriaDivision : IBacteriaDivision
{
    public const float DivisionAnimDuration = 0.5f;
    public const float DivisionFlyDistance = 0.4f;
    public const float DivisionSpeedRampDuration = 2f;
    public const float DivisionSeparationDuration = 0.25f;
    public const float DivisionSeparationImpulse = 2.5f;
    private const float NewbornShare = 0.35f;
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
        Mathf.Max(0f, energy - cost) * NewbornShare;

    public void StartDivisionAnimation(Bacterium parent, List<Bacterium> allBacteria, Transform cellsRoot)
    {
        if (parent == null || parent.animState != Bacterium.AnimState.None) return;

        if (!CanAffordDivision(parent)) return;
        float cost = GetDivisionCost(parent);
        float remaining = parent.energy - cost;
        float childEnergy = DaughterEnergy(parent.energy, cost);
        var traits = parent.PermanentTraits;
        float angle = random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 origin = parent.rb != null ? parent.rb.position : parent.pos;
        Vector2 childPos = origin + dir * 0.32f;

        var child = physics.RentBacterium();
        child.Initialize(childPos, parent.teamId, parent.isEnemy, parent.speciesId, parent.baseColor,
            traits.speed, traits.capacity, traits.radius, parent.divisionChanceMax,
            random.Range(0f, 360f) * Mathf.Deg2Rad, random.Range(3f, 8f));
        child.MutateInheritedTraits(random, child.teamId == 0 ? playerMutations : enemyMutations);

        if (parent.lifeLimit > 0) child.SetLifeLimit(parent.lifeLimit, random.Value());

        // Half stays with the mother. The newborn's unused share funds its death food.
        parent.energy = remaining * .5f;
        child.energy = childEnergy;
        child.divisionMemoryEnergy = remaining * .5f - childEnergy;
        child.vel = dir * DivisionSeparationImpulse;
        child.divisionSpeedRampTimer = child.visualDivisionSpeedRampTimer = DivisionSpeedRampDuration;
        child.divisionSeparationTimer = child.visualDivisionSeparationTimer = DivisionSeparationDuration;
        physics.AttachBacteriumBody(child, childPos, cellsRoot, allBacteria,
            parent.agent != null ? parent.agent.sim : null);

        allBacteria.Add(child);
        GameLogger.LogDivision(parent, child);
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
