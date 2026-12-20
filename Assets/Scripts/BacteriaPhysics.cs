using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Unity Physics2D implementation of IBacteriaPhysics.</summary>
public sealed class BacteriaPhysics : IBacteriaPhysics
{
    public int BacteriaLayer => 8;
    public int FoodLayer => 9;
    public int BoundsLayer => 10;
    public float CellRadius => 0.3f;
    public float BoundsWallThickness => 2f;
    public float BattleDamageCooldown => 0.25f;
    public float DamageFlashDuration => 0.18f;
    public float FleeDecisionDuration => 1f;
    public float BattleImpulse => 2.5f;

    private readonly SimulationRandom simulationRandom;

    public BacteriaPhysics(SimulationRandom simulationRandom)
    {
        this.simulationRandom = simulationRandom;
    }

    public void CreateWorldBounds(Rect worldRect, float worldBoundaryMargin, float cellRadius, Transform parent)
    {
        Rect effective = new Rect(worldRect.xMin + worldBoundaryMargin, worldRect.yMin + worldBoundaryMargin,
            worldRect.width - worldBoundaryMargin * 2f, worldRect.height - worldBoundaryMargin * 2f);
        float innerLeft = effective.xMin - cellRadius;
        float innerRight = effective.xMax + cellRadius;
        float innerBottom = effective.yMin - cellRadius;
        float innerTop = effective.yMax + cellRadius;
        float half = BoundsWallThickness * 0.5f;
        float horizontalSpan = effective.width + cellRadius * 2f + BoundsWallThickness * 2f;
        float verticalSpan = effective.height + cellRadius * 2f + BoundsWallThickness * 2f;

        CreateBoundsWall("WorldBounds_Left", new Vector2(innerLeft - half, effective.center.y),
            new Vector2(BoundsWallThickness, verticalSpan), parent);
        CreateBoundsWall("WorldBounds_Right", new Vector2(innerRight + half, effective.center.y),
            new Vector2(BoundsWallThickness, verticalSpan), parent);
        CreateBoundsWall("WorldBounds_Bottom", new Vector2(effective.center.x, innerBottom - half),
            new Vector2(horizontalSpan, BoundsWallThickness), parent);
        CreateBoundsWall("WorldBounds_Top", new Vector2(effective.center.x, innerTop + half),
            new Vector2(horizontalSpan, BoundsWallThickness), parent);
    }

    private void CreateBoundsWall(string name, Vector2 center, Vector2 size, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.layer = BoundsLayer;
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(center.x, center.y, 0f);
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    public void ClearPhysicsBodies(List<Bacterium> bacteria, List<Food> foods)
    {
        for (int i = 0; i < bacteria.Count; i++) DestroyBacteriumBody(bacteria[i]);
        for (int i = 0; i < foods.Count; i++) DestroyFoodBody(foods[i]);
    }

    public void AttachBacteriumBody(Bacterium cell, Vector2 position, Transform cellsRoot, List<Bacterium> allBacteria, List<Food> allFoods)
    {
        if (cell == null || cell.go != null) return;

        GameObject go = new GameObject("BacteriumBody");
        go.layer = BacteriaLayer;
        go.transform.SetParent(cellsRoot, false);
        go.transform.position = new Vector3(position.x, position.y, 0f);

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.position = position;
        rb.linearVelocity = cell.vel;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = CellRadius;

        BacteriaPhysicsAgent agent = go.AddComponent<BacteriaPhysicsAgent>();
        agent.sim = null; // Set by caller via SetCollisionHandler
        agent.cell = cell;

        cell.go = go;
        cell.rb = rb;
        cell.col = col;
        cell.pos = position;

        if (allBacteria != null)
        {
            for (int i = 0; i < allBacteria.Count; i++)
            {
                Bacterium other = allBacteria[i];
                if (other != cell && other.teamId == cell.teamId && other.col != null)
                    Physics2D.IgnoreCollision(col, other.col, true);
            }
        }
        if (allFoods != null)
        {
            for (int i = 0; i < allFoods.Count; i++)
            {
                if (allFoods[i].col != null) Physics2D.IgnoreCollision(col, allFoods[i].col, true);
            }
        }
    }

    public void DestroyBacteriumBody(Bacterium cell)
    {
        if (cell == null) return;
        if (cell.go != null) UnityEngine.Object.Destroy(cell.go);
        cell.go = null;
        cell.rb = null;
        cell.col = null;
    }

    public void AttachFoodBody(Food food, Transform foodsRoot, List<Bacterium> allBacteria, List<Food> allFoods)
    {
        if (food == null || food.go != null) return;

        GameObject go = new GameObject("FoodBody");
        go.layer = FoodLayer;
        go.transform.SetParent(foodsRoot, false);
        go.transform.position = new Vector3(food.pos.x, food.pos.y, 0f);

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 3f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.position = food.pos;
        rb.linearVelocity = food.vel;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = Mathf.Max(0.01f, food.radius);

        FoodPhysicsAgent agent = go.AddComponent<FoodPhysicsAgent>();
        agent.food = food;

        food.go = go;
        food.rb = rb;
        food.col = col;

        for (int i = 0; i < allBacteria.Count; i++)
        {
            if (allBacteria[i].col != null) Physics2D.IgnoreCollision(col, allBacteria[i].col, true);
        }
        for (int i = 0; i < allFoods.Count; i++)
        {
            Food other = allFoods[i];
            if (other != food && other.col != null) Physics2D.IgnoreCollision(col, other.col, true);
        }
    }

    public void DestroyFoodBody(Food food)
    {
        if (food == null) return;
        if (food.go != null) UnityEngine.Object.Destroy(food.go);
        food.go = null;
        food.rb = null;
        food.col = null;
    }

    public void SyncBacteriumFromBody(Bacterium cell)
    {
        if (cell == null || cell.rb == null) return;
        cell.pos = cell.rb.position;
        cell.vel = cell.rb.linearVelocity;
    }

    public void SyncPhysicsState(List<Bacterium> bacteria, List<Food> foods)
    {
        for (int i = 0; i < bacteria.Count; i++) SyncBacteriumFromBody(bacteria[i]);
        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food.rb == null) continue;
            food.pos = food.rb.position;
            food.vel = food.rb.linearVelocity;
        }
    }

    public void HandleBacteriaCollision(Bacterium cell, Collision2D collision, Action<Bacterium> onDeath, SimulationRandom random)
    {
        if (cell == null || collision == null) return;
        BacteriaPhysicsAgent otherAgent = collision.collider.GetComponent<BacteriaPhysicsAgent>();
        if (otherAgent == null || otherAgent.cell == null) return;

        Bacterium other = otherAgent.cell;
        if (other == cell || other.teamId == cell.teamId) return;
        if (cell.animState != Bacterium.AnimState.None || other.animState != Bacterium.AnimState.None) return;
        if (cell.battleDamageCooldown > 0f || other.battleDamageCooldown > 0f) return;

        float damageToCell = Mathf.Max(1f, cell.attack - other.defense);
        float damageToOther = Mathf.Max(1f, other.attack - cell.defense);
        cell.energy -= damageToCell;
        other.energy -= damageToOther;

        cell.battleDamageCooldown = BattleDamageCooldown;
        other.battleDamageCooldown = BattleDamageCooldown;
        cell.damageFlashTimer = DamageFlashDuration;
        other.damageFlashTimer = DamageFlashDuration;

        Vector2 cellPos = cell.rb != null ? cell.rb.position : cell.pos;
        Vector2 otherPos = other.rb != null ? other.rb.position : other.pos;
        Vector2 toOther = otherPos - cellPos;
        Vector2 impulseDir = toOther.sqrMagnitude > 0.0001f ? toOther.normalized : random.InsideUnitCircle().normalized;
        if (impulseDir.sqrMagnitude < 0.0001f) impulseDir = Vector2.right;

        cell.postImpulseFleeTimer = FleeDecisionDuration;
        other.postImpulseFleeTimer = FleeDecisionDuration;
        cell.wantToAttack = false;
        other.wantToAttack = false;
        cell.wantsToFlee = true;
        other.wantsToFlee = true;
        cell.fleeDirection = -impulseDir;
        other.fleeDirection = impulseDir;
        cell.attackDecisionTimer = FleeDecisionDuration;
        other.attackDecisionTimer = FleeDecisionDuration;
        cell.attackDecisionHadEnemy = true;
        other.attackDecisionHadEnemy = true;

        cell.vel = -impulseDir * BattleImpulse;
        other.vel = impulseDir * BattleImpulse;
        if (cell.rb != null) cell.rb.linearVelocity = cell.vel;
        if (other.rb != null) other.rb.linearVelocity = other.vel;

        if (cell.energy <= 0f) onDeath(cell);
        if (other.energy <= 0f) onDeath(other);
    }

    public void SetCollisionHandler(Bacterium cell, object sim)
    {
        if (cell == null || cell.go == null) return;
        BacteriaPhysicsAgent agent = cell.go.GetComponent<BacteriaPhysicsAgent>();
        if (agent != null) agent.sim = (BacteriaSim)sim;
    }
}