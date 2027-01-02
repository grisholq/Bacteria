using NUnit.Framework;
using UnityEngine;

public sealed class SettingsStoreTests
{
    [Test]
    public void LifeLimitsDefaultClampAndRoundTripIndependently()
    {
        string[] keys = { "GameSettings_PlayerLifeLimit", "GameSettings_EnemyLifeLimit" };
        var old = System.Array.ConvertAll(keys, key => PlayerPrefs.HasKey(key) ? (int?)PlayerPrefs.GetInt(key) : null);
        try
        {
            foreach (var key in keys) PlayerPrefs.DeleteKey(key);
            var settings = SettingsStore.Load(new SimulationSettings());
            Assert.AreEqual(300, settings.PlayerLifeLimit);
            Assert.AreEqual(300, settings.EnemyLifeLimit);
            settings.PlayerLifeLimit = 0;
            settings.EnemyLifeLimit = 5000;
            SettingsStore.Clamp(settings);
            Assert.AreEqual(10, settings.PlayerLifeLimit);
            Assert.AreEqual(3600, settings.EnemyLifeLimit);
            typeof(SettingsStore).GetMethod("SaveLifeLimits",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { settings });
            var loaded = SettingsStore.Load(new SimulationSettings());
            Assert.AreEqual(10, loaded.PlayerLifeLimit);
            Assert.AreEqual(3600, loaded.EnemyLifeLimit);
        }
        finally
        {
            for (int i = 0; i < keys.Length; i++)
                if (old[i].HasValue) PlayerPrefs.SetInt(keys[i], old[i].Value);
                else PlayerPrefs.DeleteKey(keys[i]);
        }
    }

    [Test]
    public void OldPreferencesDefaultToZeroThroughTenAndBothRangesRoundTrip()
    {
        string[] keys = { "GameSettings_PlayerMutationMin", "GameSettings_PlayerMutationMax",
                          "GameSettings_EnemyMutationMin", "GameSettings_EnemyMutationMax" };
        var old = System.Array.ConvertAll(keys, key => PlayerPrefs.HasKey(key) ? (float?)PlayerPrefs.GetFloat(key) : null);
        try
        {
            foreach (var key in keys) PlayerPrefs.DeleteKey(key);
            var settings = SettingsStore.Load(new SimulationSettings());
            Assert.AreEqual(new Vector2(0, 10), settings.PlayerMutations);
            Assert.AreEqual(new Vector2(0, 10), settings.EnemyMutations);
            settings.PlayerMutations = new Vector2(2.5f, 9.1f);
            settings.EnemyMutations = Vector2.zero;
            typeof(SettingsStore).GetMethod("SaveMutationRanges",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { settings });
            var loaded = SettingsStore.Load(new SimulationSettings());
            Assert.AreEqual(settings.PlayerMutations, loaded.PlayerMutations);
            Assert.AreEqual(settings.EnemyMutations, loaded.EnemyMutations);
        }
        finally
        {
            for (int i = 0; i < keys.Length; i++)
                if (old[i].HasValue) PlayerPrefs.SetFloat(keys[i], old[i].Value);
                else PlayerPrefs.DeleteKey(keys[i]);
        }
    }

    [Test]
    public void MutationSettingsHaveIndependentDefaultsAndBoundedDecimalLimits()
    {
        var settings = new SimulationSettings();
        Assert.AreEqual(new Vector2(0, 10), settings.PlayerMutations);
        Assert.AreEqual(new Vector2(0, 10), settings.EnemyMutations);
        settings.PlayerMutations = new Vector2(-1, 52);
        settings.EnemyMutations = new Vector2(4.31f, 2);
        SettingsStore.Clamp(settings);
        Assert.AreEqual(new Vector2(0, 50), settings.PlayerMutations);
        Assert.AreEqual(new Vector2(4.3f, 4.3f), settings.EnemyMutations);
        Assert.AreEqual(new Vector2(.5f, 2), BenchmarkProfile.Create().EnemyMutations);
    }

    [Test]
    public void Clamp_keeps_all_values_inside_configured_ranges()
    {
        SimulationSettings settings = SimulationSettings.CreateDefaults(
            0f, 100f, 0, 101, -5, 20f, 1f, 20f, 50f, 0f, 1000f, 0f, -1f, 9999f);

        SettingsStore.Clamp(settings);

        Assert.AreEqual(SettingsStore.MinFoodSpawnRate, settings.FoodSpawnRate);
        Assert.AreEqual(SettingsStore.MaxFoodEnergy, settings.FoodEnergy);
        Assert.AreEqual(SettingsStore.MaxStartCount, settings.PlayerStartCount);
        Assert.AreEqual(SettingsStore.MinStartCount, settings.EnemyStartCount);
        Assert.AreEqual(SettingsStore.MaxBacteriaSpeed, settings.PlayerSpeed);
        Assert.AreEqual(SettingsStore.MinBacteriaEnergy, settings.PlayerEnergyCapacity);
        Assert.AreEqual(SettingsStore.MaxBacteriaSearch, settings.PlayerSearchRadius);
        Assert.AreEqual(SettingsStore.MaxDivisionChance, settings.PlayerDivisionChance);
        Assert.AreEqual(SettingsStore.MinBacteriaSpeed, settings.EnemySpeed);
        Assert.AreEqual(SettingsStore.MaxBacteriaEnergy, settings.EnemyEnergyCapacity);
        Assert.AreEqual(SettingsStore.MinBacteriaSearch, settings.EnemySearchRadius);
        Assert.AreEqual(SettingsStore.MinDivisionChance, settings.EnemyDivisionChance);
        Assert.AreEqual(SettingsStore.MaxMapSize, settings.MapSize);
    }

    [Test]
    public void TryValidate_accepts_valid_inputs()
    {
        bool valid = SettingsStore.TryValidate(ValidRaw(), out SimulationSettings settings, out string error);

        Assert.IsTrue(valid);
        Assert.IsNull(error);
        Assert.AreEqual(10f, settings.FoodSpawnRate);
        Assert.AreEqual(3, settings.EnemyStartCount);
        Assert.AreEqual(4f, settings.PlayerDivisionChance);
    }

    [Test]
    public void TryValidate_rejects_food_spawn_rate_out_of_range()
    {
        SimulationSettingsText raw = ValidRaw();
        raw.FoodSpawnRate = "0";

        bool valid = SettingsStore.TryValidate(raw, out SimulationSettings settings, out string error);

        Assert.IsFalse(valid);
        Assert.IsNull(settings);
        Assert.AreEqual("Еда в сек: 1 - 40", error);
    }

    [Test]
    public void TryValidate_rejects_non_numeric_enemy_energy()
    {
        SimulationSettingsText raw = ValidRaw();
        raw.EnemyEnergyCapacity = "abc";

        bool valid = SettingsStore.TryValidate(raw, out SimulationSettings settings, out string error);

        Assert.IsFalse(valid);
        Assert.IsNull(settings);
        Assert.AreEqual("Энергия врага: 10 - 500", error);
    }

    [TestCase(1, 100, true)]
    [TestCase(100, 1, true)]
    [TestCase(100, 100, true)]
    [TestCase(0, 3, false)]
    [TestCase(3, 0, false)]
    [TestCase(101, 3, false)]
    [TestCase(3, 101, false)]
    public void Starting_counts_have_the_same_limits(int player, int enemy, bool valid)
    {
        var raw = ValidRaw();
        raw.PlayerStartCount = player.ToString();
        raw.EnemyStartCount = enemy.ToString();
        Assert.AreEqual(valid, SettingsStore.TryValidate(raw, out var settings, out var error), error);
        if (!valid) return;
        Assert.AreEqual(player, settings.PlayerStartCount);
        Assert.AreEqual(enemy, settings.EnemyStartCount);
    }

    [Test]
    public void WorldSizeAccepts300AndRejects301()
    {
        var raw = ValidRaw();
        raw.MapSize = "300";
        Assert.IsTrue(SettingsStore.TryValidate(raw, out var settings, out var error), error);
        SettingsStore.Clamp(settings);
        Assert.AreEqual(300f, settings.MapSize);
        raw.MapSize = "301";
        Assert.IsFalse(SettingsStore.TryValidate(raw, out _, out _));
    }

    private static SimulationSettingsText ValidRaw()
    {
        return new SimulationSettingsText
        {
            FoodSpawnRate = "10",
            FoodEnergy = "10",
            InitialFoodCount = "30",
            PlayerStartCount = "1",
            EnemyStartCount = "3",
            PlayerSpeed = "2",
            PlayerEnergyCapacity = "100",
            PlayerSearchRadius = "3",
            PlayerDivisionChance = "4",
            EnemySpeed = "2",
            EnemyEnergyCapacity = "100",
            EnemySearchRadius = "3",
            EnemyDivisionChance = "4",
            MapSize = "25"
        };
    }
}
