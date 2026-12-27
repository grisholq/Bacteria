using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Unity Physics2D implementation of IBacteriaPhysics.</summary>
public sealed class BacteriaPhysics : IBacteriaPhysics
{
    public int BacteriaLayer => 8;
    public int FoodLayer => 9;
    public int BoundsLayer => SimulationMap.BoundsLayer;
    public float CellRadius => 0.3f;
    public float BoundsWallThickness => SimulationMap.BoundsWallThickness;
    public float BattleDamageCooldown => 0.25f;
    public float DamageFlashDuration => 0.18f;
    public float FleeDecisionDuration => 1f;
    public float BattleImpulse => 2.5f;

    private readonly SimulationRandom simulationRandom;
    private readonly Stack<GameObject> freeFoodBodies = new Stack<GameObject>();

    public BacteriaPhysics(SimulationRandom simulationRandom)
    {
        this.simulationRandom = simulationRandom;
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
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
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
        // Destroy runs at frame end. Retire the collider before any further fixed steps.
        if (cell.rb != null) cell.rb.simulated = false;
        if (cell.go != null) UnityEngine.Object.Destroy(cell.go);
        cell.go = null;
        cell.rb = null;
        cell.col = null;
    }

    public void AttachFoodBody(Food food, Transform foodsRoot, List<Bacterium> allBacteria, List<Food> allFoods)
    {
        if (food == null || food.go != null) return;

        GameObject go;
        Rigidbody2D rb;
        CircleCollider2D col;
        FoodPhysicsAgent agent;
        if (freeFoodBodies.Count > 0)
        {
            go = freeFoodBodies.Pop();
            rb = go.GetComponent<Rigidbody2D>();
            col = go.GetComponent<CircleCollider2D>();
            agent = go.GetComponent<FoodPhysicsAgent>();
        }
        else
        {
            go = new GameObject("FoodBody");
            go.layer = FoodLayer;

            rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 3f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            col = go.AddComponent<CircleCollider2D>();

            agent = go.AddComponent<FoodPhysicsAgent>();
        }

        go.SetActive(true);
        go.transform.SetParent(foodsRoot, false);
        go.transform.SetPositionAndRotation(new Vector3(food.pos.x, food.pos.y, 0f), Quaternion.identity);
        go.transform.localScale = Vector3.one;
        rb.simulated = true;
        rb.position = food.pos;
        rb.linearVelocity = food.vel;
        col.radius = Mathf.Max(0.01f, food.radius);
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
        if (food.rb != null) food.rb.simulated = false;
        if (food.go != null)
        {
            FoodPhysicsAgent agent = food.go.GetComponent<FoodPhysicsAgent>();
            if (agent != null) agent.food = null;
            food.go.SetActive(false);
            freeFoodBodies.Push(food.go);
        }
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

        (float damageToCell, float damageToOther) = BacteriaCombat.CalculateDamage(cell.energy, other.energy);
        cell.energy -= damageToCell;
        other.energy -= damageToOther;

        cell.battleDamageCooldown = BattleDamageCooldown;
        other.battleDamageCooldown = BattleDamageCooldown;
        cell.damageFlashTimer = DamageFlashDuration;
        other.damageFlashTimer = DamageFlashDuration;
        cell.visualDamageFlashTimer = DamageFlashDuration;
        other.visualDamageFlashTimer = DamageFlashDuration;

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
