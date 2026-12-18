using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public sealed class FoodSpawnClampTests
{
    [Test]
    public void SpawnRandomFood_clamped_within_world_bounds()
    {
        // Arrange
        var foodSystem = new BacteriaSim.Food.BacteriaFoodSystem(
            new List<BacteriaSim.Food.Food>(), new Sprite[0],
            new Rect(0f, 0f, 100f, 100f), new BacteriaSim.SimulationRandom(0));

        // Act - simulate SpawnRandomFood calling SpawnAt with random pos outside bounds
        Vector2 randomPos = new Vector2(-50f, -50f); // way outside
        Vector2 clamped = foodSystem.SpawnAt(randomPos, foodSystem.worldBounds.center, 10f);

        // Assert
        Assert.GreaterOrEqual(clamped.x, foodSystem.worldBounds.xMin);
        Assert.LessOrEqual(clamped.x, foodSystem.worldBounds.xMax);
        Assert.GreaterOrEqual(clamped.y, foodSystem.worldBounds.yMin);
        Assert.LessOrEqual(clamped.y, foodSystem.worldBounds.yMax);
    }

    [Test]
    public void SpawnAt_clamp_x_min()
    {
        // Arrange
        var foodSystem = new BacteriaSim.Food.BacteriaFoodSystem(
            new List<BacteriaSim.Food.Food>(), new Sprite[0],
            new Rect(10f, 10f, 100f, 100f), new BacteriaSim.SimulationRandom(0));

        // Act: pos.x is below xMin
        Vector2 pos = new Vector2(5f, 50f);
        Vector2 result = foodSystem.SpawnAt(pos, foodSystem.worldBounds.center, 10f);

        // Assert
        Assert.AreEqual(10f, result.x); // clamped to xMin
    }

    [Test]
    public void SpawnAt_clamp_x_max()
    {
        // Arrange
        var foodSystem = new BacteriaSim.Food.BacteriaFoodSystem(
            new List<BacteriaSim.Food.Food>(), new Sprite[0],
            new Rect(10f, 10f, 100f, 100f), new BacteriaSim.SimulationRandom(0));

        // Act: pos.x is above xMax
        Vector2 pos = new Vector2(195f, 50f);
        Vector2 result = foodSystem.SpawnAt(pos, foodSystem.worldBounds.center, 10f);

        // Assert
        Assert.AreEqual(110f, result.x); // clamped to xMax (10 + 100)
    }

    [Test]
    public void SpawnAt_clamp_y_min()
    {
        // Arrange
        var foodSystem = new BacteriaSim.Food.BacteriaFoodSystem(
            new List<BacteriaSim.Food.Food>(), new Sprite[0],
            new Rect(10f, 10f, 100f, 100f), new BacteriaSim.SimulationRandom(0));

        // Act: pos.y is below yMin
        Vector2 pos = new Vector2(50f, 5f);
        Vector2 result = foodSystem.SpawnAt(pos, foodSystem.worldBounds.center, 10f);

        // Assert
        Assert.AreEqual(10f, result.y); // clamped to yMin
    }

    [Test]
    public void SpawnAt_clamp_y_max()
    {
        // Arrange
        var foodSystem = new BacteriaSim.Food.BacteriaFoodSystem(
            new List<BacteriaSim.Food.Food>(), new Sprite[0],
            new Rect(10f, 10f, 100f, 100f), new BacteriaSim.SimulationRandom(0));

        // Act: pos.y is above yMax
        Vector2 pos = new Vector2(50f, 195f);
        Vector2 result = foodSystem.SpawnAt(pos, foodSystem.worldBounds.center, 10f);

        // Assert
        Assert.AreEqual(110f, result.y); // clamped to yMax (10 + 100)
    }
}