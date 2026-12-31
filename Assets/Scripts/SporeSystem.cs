using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SporeSystem
{
    public sealed class Spore
    {
        public Vector2 position;
        public int team;
        public string species;
        public Color color;
        public float speed, capacity, radius, chance;
        internal float age, nextCheck;
        internal GameObject visual;
    }

    private readonly List<Spore> spores = new();
    private readonly List<Food> meals = new();
    private readonly BalanceConfig config;
    private readonly SimulationRandom random;
    private readonly BacteriaFoodSystem foodSystem;
    private readonly List<Bacterium> cells;
    public event Action<Spore, float> Germinated;
    public event Action<Spore> Dropped;

    public SporeSystem(BalanceConfig config, SimulationRandom random, BacteriaFoodSystem foodSystem, List<Bacterium> cells)
    {
        this.config = config;
        this.random = random;
        this.foodSystem = foodSystem;
        this.cells = cells;
    }

    public int Count(int team)
    {
        int count = 0;
        foreach (var spore in spores)
            if (spore.team == team) count++;
        return count;
    }

    public void Drop(Bacterium cell, bool combat)
    {
        float chance = combat ? config.combatSporeChance : config.starvationSporeChance;
        if (chance <= 0f || (chance < 1f && random.Value() >= chance)) return;
        // Keep a snapshot. The parent may be pooled long before germination.
        var traits = cell.PermanentTraits;
        var spore = new Spore
        {
            position = cell.pos, team = cell.teamId, species = cell.speciesId, color = cell.baseColor,
            speed = traits.speed, capacity = traits.capacity, radius = traits.radius,
            chance = cell.divisionChanceMax, nextCheck = config.sporeMaturity
        };
        spores.Add(spore);
        Dropped?.Invoke(spore);
    }

    public void Tick(float dt)
    {
        for (int i = spores.Count - 1; i >= 0; i--)
        {
            var spore = spores[i];
            spore.age += dt;
            if (spore.age >= config.sporeLifetime)
            {
                Remove(i);
                continue;
            }
            if (spore.age < spore.nextCheck) continue;
            spore.nextCheck = spore.age + config.visionInterval;
            if (!CanGrow(spore)) continue;

            float energy = 0f;
            foreach (var meal in meals)
            {
                energy += meal.amount * config.foodEnergyGainMultiplier;
                foodSystem.ConsumeFood(meal);
            }
            Remove(i);
            Germinated?.Invoke(spore, Mathf.Min(spore.capacity, energy));
        }
    }

    private bool CanGrow(Spore spore)
    {
        float range = config.sporeRadius * config.sporeRadius;
        meals.Clear();
        var foods = foodSystem.GetFoods();
        for (int i = 0; i < foods.Count; i++)
        {
            var food = foods[i];
            if (food.isMutagen || food.deathDrop || food.eaterId != 0 || food.amount <= 0f ||
                (food.pos - spore.position).sqrMagnitude > range) continue;
            meals.Add(food);
            if (meals.Count >= config.sporeMeals) break;
        }
        if (meals.Count == 0 || meals.Count < config.sporeMeals) return false;
        foreach (var cell in cells)
            if (cell.teamId != spore.team && cell.energy > 0f && cell.animState != Bacterium.AnimState.Dying &&
                (cell.pos - spore.position).sqrMagnitude <= range) return false;
        return true;
    }

    private void Remove(int index)
    {
        if (spores[index].visual != null) UnityEngine.Object.Destroy(spores[index].visual);
        spores.RemoveAt(index);
    }

    public void Clear()
    {
        while (spores.Count > 0) Remove(spores.Count - 1);
        meals.Clear();
    }
}
