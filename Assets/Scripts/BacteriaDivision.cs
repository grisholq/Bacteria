using UnityEngine;
using System.Collections.Generic;

public class BacteriaDivision : IBacteriaDivision
{
    public const float DivisionAnimDuration = 0.5f;
    public const float DivisionFlyDistance = 0.4f;
    public const float DivisionSpeedRampDuration = 2f;
    public const float DivisionEnergyToFoodFraction = 0.30f;
    public const float DivisionEnergyToDaughtersFraction = 0.70f;
    public const int DivisionFoodPieceCountMin = 2;
    public const int DivisionFoodPieceCountMax = 3;
    public const float DivisionCostPerPercent = 0.8f;
    public const float MinDivisionChance = 0.01f;
    public const float MaxDivisionChance = 0.07f;

    private readonly IBacteriaPhysics physics;
    private readonly BacteriaFoodSystem foodSystem;
    private readonly SimulationRandom random;

    public BacteriaDivision(IBacteriaPhysics physics, BacteriaFoodSystem foodSystem, SimulationRandom random)
    {
        this.physics = physics;
        this.foodSystem = foodSystem;
        this.random = random;
    }

    public void StartDivisionAnimation(Bacterium parent)
    {
        if (parent.animState != Bacterium.AnimState.None) return;

        float cost = GetDivisionCost(parent);
        if (parent.energy <= cost)
        {
            parent.energy = 0f;
            return; // Caller handles death
        }
        parent.energy -= cost;

        float angle = random.Range(0f, 360f) * Mathf.Deg2Rad;
        parent.animDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        parent.animState = Bacterium.AnimState.Dividing;
        parent.animTimer = 0f;
        parent.animScale = 1f;
        if (parent.rb != null) parent.rb.linearVelocity = Vector2.zero;
    }

    public void FinalizeDivision(Bacterium parent, List<Bacterium> allBacteria, SimulationRandom random, Transform cellsRoot)
    {
        if (parent == null) { GameLogger.Log("ERROR: parent is null in FinalizeDivision"); return; }
        if (cellsRoot == null) { GameLogger.Log("WARNING: cellsRoot is null in FinalizeDivision"); }

        GameLogger.LogFormat("DIVISION START: Parent Team={0} Energy={1:F1} cellsRoot={2}", parent.teamId, parent.energy, cellsRoot != null ? cellsRoot.name : "NULL");

        float totalEnergy = parent.energy;

        float divisionMemoryEnergy = totalEnergy * DivisionEnergyToFoodFraction * 0.5f;
        float daughterEnergy = (totalEnergy * DivisionEnergyToDaughtersFraction) * 0.5f;

        Vector2 childOffset = parent.animDirection * DivisionFlyDistance;
        Vector2 childPos = parent.pos + childOffset;

        Bacterium child = new Bacterium
        {
            pos = childPos,
            vel = parent.animDirection * parent.speed * 0.1f,
            energy = daughterEnergy,
            energyCapacity = parent.energyCapacity,
            speed = parent.speed,
            detectionRadius = parent.detectionRadius,
            attack = parent.attack,
            defense = parent.defense,
            age = 0f,
            baseColor = parent.baseColor,
            speciesId = parent.speciesId,
            isEnemy = parent.isEnemy,
            teamId = parent.teamId,
            wanderAngle = random.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = random.Range(3f, 8f),
            acceleration = 50f,
            currentHeading = random.Range(0f, 360f),
            divisionMemoryEnergy = divisionMemoryEnergy,
            divisionSpeedRampTimer = DivisionSpeedRampDuration,
            animState = Bacterium.AnimState.None,
            animTimer = 0f,
            animScale = 1f,
            divisionChanceMax = parent.divisionChanceMax
        };

        GameLogger.LogFormat("DIVISION: Creating child Team={0} Pos={1:F2},{2:F2} Energy={3:F1} cellsRoot={4}",
            child.teamId, childPos.x, childPos.y, daughterEnergy, cellsRoot != null ? cellsRoot.name : "NULL");

        physics.AttachBacteriumBody(child, childPos, cellsRoot, allBacteria, null);
        var parentAgent = parent.go != null ? parent.go.GetComponent<BacteriaPhysicsAgent>() : null;
        if (parentAgent != null) physics.SetCollisionHandler(child, parentAgent.sim);

        GameLogger.LogFormat("DIVISION: After AttachBacteriumBody child Team={0}", child.teamId);

        Vector2 parentPos = parent.pos - childOffset;
        parent.pos = parentPos;
        parent.vel = -parent.animDirection * parent.speed * 0.1f;
        parent.energy = daughterEnergy;
        parent.divisionMemoryEnergy = divisionMemoryEnergy;
        parent.age = 0f;
        parent.animState = Bacterium.AnimState.None;
        parent.animTimer = 0f;
        parent.animScale = 1f;
        parent.divisionSpeedRampTimer = DivisionSpeedRampDuration;
        parent.attackDecisionTimer = 0f;
        parent.attackDecisionHadEnemy = false;
        parent.wantsToFlee = false;
        parent.fleeDirection = Vector2.zero;
        parent.postImpulseFleeTimer = 0f;
        parent.targetEnemy = null;
        parent.targetEnemyTimer = 0f;

        GameLogger.LogFormat("DIVISION: Parent restored Pos={0:F2},{1:F2} energy={2:F1}", parent.pos.x, parent.pos.y, parent.energy);

        allBacteria.Add(child);
        GameLogger.LogDivision(parent, child);

        GameLogger.LogFormat("DIVISION END: Total bacteria count now={0}", allBacteria.Count);
    }

    public void UpdateDivisionAnimation(Bacterium cell, float deltaTime)
    {
        float t = Mathf.Clamp01(cell.animTimer / DivisionAnimDuration);
        cell.animScale = 1f - t;

        if (t >= 1f)
        {
            // Animation complete - caller handles FinalizeDivision
        }
    }

    public bool CanAffordDivision(Bacterium cell)
    {
        float cost = GetDivisionCost(cell);
        return cell.energy > cost;
    }

    public float GetDivisionCost(Bacterium cell)
    {
        return cell.divisionChanceMax * 100f * DivisionCostPerPercent;
    }
}