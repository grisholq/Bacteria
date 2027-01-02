using UnityEngine;

/// <summary>Persistence, ranges and validation for start-screen settings.</summary>
public static class SettingsStore
{
    public const float MinFoodSpawnRate = 1f;
    public const float MaxFoodSpawnRate = 40f;
    public const float MinFoodEnergy = 1f;
    public const float MaxFoodEnergy = 50f;
    public const int MinInitialFood = 1;
    public const int MaxInitialFood = 500;
    public const int MinStartCount = 1;
    public const int MaxStartCount = 100;
    public const int DefaultStartCount = 3;
    public const float MinBacteriaSpeed = 0.5f;
    public const float MaxBacteriaSpeed = 10f;
    public const float MinBacteriaEnergy = 10f;
    public const float MaxBacteriaEnergy = 500f;
    public const float MinBacteriaSearch = 0.5f;
    public const float MaxBacteriaSearch = 15f;
    public const float MinDivisionChance = 0f;
    public const float MaxDivisionChance = 20f;
    public const float MinMapSize = 1f;
    public const float MaxMapSize = 300f;

    private const string PrefFoodSpawnRate = "GameSettings_FoodSpawnRate";
    private const string PrefFoodEnergy = "GameSettings_FoodEnergy";
    private const string PrefInitialFoodCount = "GameSettings_InitialFoodCount";
    private const string PrefPlayerStartCount = "GameSettings_PlayerStartCount";
    private const string PrefEnemyStartCount = "GameSettings_EnemyStartCount";
    private const string PrefPlayerSpeed = "GameSettings_PlayerSpeed";
    private const string PrefPlayerEnergy = "GameSettings_PlayerEnergy";
    private const string PrefPlayerSearch = "GameSettings_PlayerSearch";
    private const string PrefPlayerDivision = "GameSettings_PlayerDivision";
    private const string PrefEnemySpeed = "GameSettings_EnemySpeed";
    private const string PrefEnemyEnergy = "GameSettings_EnemyEnergy";
    private const string PrefEnemySearch = "GameSettings_EnemySearch";
    private const string PrefEnemyDivision = "GameSettings_EnemyDivision";
    private const string PrefMapSize = "GameSettings_MapSize";
    public const float MaxMutation = 50f;
    public const int MinLifeLimit = 10, MaxLifeLimit = 3600;
    private const string PlayerLife = "GameSettings_PlayerLifeLimit";
    private const string EnemyLife = "GameSettings_EnemyLifeLimit";
    private const string PlayerMutations = "GameSettings_PlayerMutation";
    private const string EnemyMutations = "GameSettings_EnemyMutation";

    public static Vector2 MutationRange(Vector2 value)
    {
        float Bound(float number, float fallback) => float.IsNaN(number) || float.IsInfinity(number)
            ? fallback : Mathf.Round(Mathf.Clamp(number, 0f, MaxMutation) * 10f) / 10f;
        float min = Bound(value.x, SimulationSettings.DefaultMutations.x);
        return new Vector2(min, Mathf.Max(min, Bound(value.y, SimulationSettings.DefaultMutations.y)));
    }

    private static Vector2 ReadRange(string key, Vector2 fallback) =>
        new Vector2(PlayerPrefs.GetFloat(key + "Min", fallback.x), PlayerPrefs.GetFloat(key + "Max", fallback.y));

    private static void WriteRange(string key, Vector2 range)
    {
        PlayerPrefs.SetFloat(key + "Min", range.x);
        PlayerPrefs.SetFloat(key + "Max", range.y);
    }

    public static SimulationSettings Load(SimulationSettings defaults)
    {
        SimulationSettings settings = SimulationSettings.CreateDefaults(
            PlayerPrefs.GetFloat(PrefFoodSpawnRate, defaults.FoodSpawnRate),
            PlayerPrefs.GetFloat(PrefFoodEnergy, defaults.FoodEnergy),
            PlayerPrefs.GetInt(PrefInitialFoodCount, defaults.InitialFoodCount),
            PlayerPrefs.GetInt(PrefPlayerStartCount, defaults.PlayerStartCount),
            PlayerPrefs.GetInt(PrefEnemyStartCount, defaults.EnemyStartCount),
            PlayerPrefs.GetFloat(PrefPlayerSpeed, defaults.PlayerSpeed),
            PlayerPrefs.GetFloat(PrefPlayerEnergy, defaults.PlayerEnergyCapacity),
            PlayerPrefs.GetFloat(PrefPlayerSearch, defaults.PlayerSearchRadius),
            PlayerPrefs.GetFloat(PrefPlayerDivision, defaults.PlayerDivisionChance),
            PlayerPrefs.GetFloat(PrefEnemySpeed, defaults.EnemySpeed),
            PlayerPrefs.GetFloat(PrefEnemyEnergy, defaults.EnemyEnergyCapacity),
            PlayerPrefs.GetFloat(PrefEnemySearch, defaults.EnemySearchRadius),
            PlayerPrefs.GetFloat(PrefEnemyDivision, defaults.EnemyDivisionChance),
            PlayerPrefs.GetFloat(PrefMapSize, defaults.MapSize));
        settings.PlayerLifeLimit = PlayerPrefs.GetInt(PlayerLife, defaults.PlayerLifeLimit);
        settings.EnemyLifeLimit = PlayerPrefs.GetInt(EnemyLife, defaults.EnemyLifeLimit);
        settings.PlayerMutations = ReadRange(PlayerMutations, defaults.PlayerMutations);
        settings.EnemyMutations = ReadRange(EnemyMutations, defaults.EnemyMutations);
        Clamp(settings);
        return settings;
    }

    public static void Save(SimulationSettings settings)
    {
        PlayerPrefs.SetFloat(PrefFoodSpawnRate, settings.FoodSpawnRate);
        PlayerPrefs.SetFloat(PrefFoodEnergy, settings.FoodEnergy);
        PlayerPrefs.SetInt(PrefInitialFoodCount, settings.InitialFoodCount);
        PlayerPrefs.SetInt(PrefPlayerStartCount, settings.PlayerStartCount);
        PlayerPrefs.SetInt(PrefEnemyStartCount, settings.EnemyStartCount);
        PlayerPrefs.SetFloat(PrefPlayerSpeed, settings.PlayerSpeed);
        PlayerPrefs.SetFloat(PrefPlayerEnergy, settings.PlayerEnergyCapacity);
        PlayerPrefs.SetFloat(PrefPlayerSearch, settings.PlayerSearchRadius);
        PlayerPrefs.SetFloat(PrefPlayerDivision, settings.PlayerDivisionChance);
        PlayerPrefs.SetFloat(PrefEnemySpeed, settings.EnemySpeed);
        PlayerPrefs.SetFloat(PrefEnemyEnergy, settings.EnemyEnergyCapacity);
        PlayerPrefs.SetFloat(PrefEnemySearch, settings.EnemySearchRadius);
        PlayerPrefs.SetFloat(PrefEnemyDivision, settings.EnemyDivisionChance);
        PlayerPrefs.SetFloat(PrefMapSize, settings.MapSize);
        SaveLifeLimits(settings);
        SaveMutationRanges(settings);
        PlayerPrefs.Save();
    }

    private static void SaveLifeLimits(SimulationSettings settings)
    {
        PlayerPrefs.SetInt(PlayerLife, settings.PlayerLifeLimit);
        PlayerPrefs.SetInt(EnemyLife, settings.EnemyLifeLimit);
    }

    private static void SaveMutationRanges(SimulationSettings settings)
    {
        WriteRange(PlayerMutations, settings.PlayerMutations);
        WriteRange(EnemyMutations, settings.EnemyMutations);
    }

    public static void Clamp(SimulationSettings settings)
    {
        settings.FoodSpawnRate = Mathf.Clamp(settings.FoodSpawnRate, MinFoodSpawnRate, MaxFoodSpawnRate);
        settings.FoodEnergy = Mathf.Clamp(settings.FoodEnergy, MinFoodEnergy, MaxFoodEnergy);
        settings.InitialFoodCount = Mathf.Clamp(settings.InitialFoodCount, MinInitialFood, MaxInitialFood);
        settings.PlayerStartCount = Mathf.Clamp(settings.PlayerStartCount, MinStartCount, MaxStartCount);
        settings.EnemyStartCount = Mathf.Clamp(settings.EnemyStartCount, MinStartCount, MaxStartCount);
        settings.PlayerSpeed = Mathf.Clamp(settings.PlayerSpeed, MinBacteriaSpeed, MaxBacteriaSpeed);
        settings.PlayerEnergyCapacity = Mathf.Clamp(settings.PlayerEnergyCapacity, MinBacteriaEnergy, MaxBacteriaEnergy);
        settings.PlayerSearchRadius = Mathf.Clamp(settings.PlayerSearchRadius, MinBacteriaSearch, MaxBacteriaSearch);
        settings.PlayerDivisionChance = Mathf.Clamp(settings.PlayerDivisionChance, MinDivisionChance, MaxDivisionChance);
        settings.EnemySpeed = Mathf.Clamp(settings.EnemySpeed, MinBacteriaSpeed, MaxBacteriaSpeed);
        settings.EnemyEnergyCapacity = Mathf.Clamp(settings.EnemyEnergyCapacity, MinBacteriaEnergy, MaxBacteriaEnergy);
        settings.EnemySearchRadius = Mathf.Clamp(settings.EnemySearchRadius, MinBacteriaSearch, MaxBacteriaSearch);
        settings.EnemyDivisionChance = Mathf.Clamp(settings.EnemyDivisionChance, MinDivisionChance, MaxDivisionChance);
        settings.MapSize = Mathf.Clamp(settings.MapSize, MinMapSize, MaxMapSize);
        settings.PlayerLifeLimit = Mathf.Clamp(settings.PlayerLifeLimit, MinLifeLimit, MaxLifeLimit);
        settings.EnemyLifeLimit = Mathf.Clamp(settings.EnemyLifeLimit, MinLifeLimit, MaxLifeLimit);
        settings.PlayerMutations = MutationRange(settings.PlayerMutations);
        settings.EnemyMutations = MutationRange(settings.EnemyMutations);
    }

    public static bool TryValidate(SimulationSettingsText raw, out SimulationSettings settings, out string error)
    {
        settings = null;
        error = null;

        if (!float.TryParse(raw.FoodSpawnRate, out float spawnRate) || spawnRate < MinFoodSpawnRate || spawnRate > MaxFoodSpawnRate)
        {
            error = $"Еда в сек: {MinFoodSpawnRate} - {MaxFoodSpawnRate}";
            return false;
        }
        if (!float.TryParse(raw.FoodEnergy, out float energy) || energy < MinFoodEnergy || energy > MaxFoodEnergy)
        {
            error = $"Энергия еды: {MinFoodEnergy} - {MaxFoodEnergy}";
            return false;
        }
        if (!int.TryParse(raw.InitialFoodCount, out int initialFood) || initialFood < MinInitialFood || initialFood > MaxInitialFood)
        {
            error = $"Еда в начале: {MinInitialFood} - {MaxInitialFood}";
            return false;
        }
        if (!int.TryParse(raw.PlayerStartCount, out int playerCount) || playerCount < MinStartCount || playerCount > MaxStartCount)
        {
            error = $"Игрок: {MinStartCount} - {MaxStartCount}";
            return false;
        }
        if (!int.TryParse(raw.EnemyStartCount, out int enemyCount) || enemyCount < MinStartCount || enemyCount > MaxStartCount)
        {
            error = $"Враги: {MinStartCount} - {MaxStartCount}";
            return false;
        }
        if (!float.TryParse(raw.PlayerSpeed, out float pSpeed) || pSpeed < MinBacteriaSpeed || pSpeed > MaxBacteriaSpeed)
        {
            error = $"Скорость игрока: {MinBacteriaSpeed:0.#} - {MaxBacteriaSpeed:0.#}";
            return false;
        }
        if (!float.TryParse(raw.PlayerEnergyCapacity, out float pEnergy) || pEnergy < MinBacteriaEnergy || pEnergy > MaxBacteriaEnergy)
        {
            error = $"Энергия игрока: {MinBacteriaEnergy:0} - {MaxBacteriaEnergy:0}";
            return false;
        }
        if (!float.TryParse(raw.PlayerSearchRadius, out float pSearch) || pSearch < MinBacteriaSearch || pSearch > MaxBacteriaSearch)
        {
            error = $"Поиск игрока: {MinBacteriaSearch:0.#} - {MaxBacteriaSearch:0.#}";
            return false;
        }
        if (!float.TryParse(raw.EnemySpeed, out float eSpeed) || eSpeed < MinBacteriaSpeed || eSpeed > MaxBacteriaSpeed)
        {
            error = $"Скорость врага: {MinBacteriaSpeed:0.#} - {MaxBacteriaSpeed:0.#}";
            return false;
        }
        if (!float.TryParse(raw.EnemyEnergyCapacity, out float eEnergy) || eEnergy < MinBacteriaEnergy || eEnergy > MaxBacteriaEnergy)
        {
            error = $"Энергия врага: {MinBacteriaEnergy:0} - {MaxBacteriaEnergy:0}";
            return false;
        }
        if (!float.TryParse(raw.EnemySearchRadius, out float eSearch) || eSearch < MinBacteriaSearch || eSearch > MaxBacteriaSearch)
        {
            error = $"Поиск врага: {MinBacteriaSearch:0.#} - {MaxBacteriaSearch:0.#}";
            return false;
        }
        if (!float.TryParse(raw.PlayerDivisionChance, out float pDivision) || pDivision < MinDivisionChance || pDivision > MaxDivisionChance)
        {
            error = $"Размножение игрока: {MinDivisionChance:0.#} - {MaxDivisionChance:0.#}%";
            return false;
        }
        if (!float.TryParse(raw.EnemyDivisionChance, out float eDivision) || eDivision < MinDivisionChance || eDivision > MaxDivisionChance)
        {
            error = $"Размножение врага: {MinDivisionChance:0.#} - {MaxDivisionChance:0.#}%";
            return false;
        }

        if (!float.TryParse(raw.MapSize, out float mapSize) || mapSize < MinMapSize || mapSize > MaxMapSize)
        {
            error = $"Размер карты: {MinMapSize:0} - {MaxMapSize:0}";
            return false;
        }

        settings = SimulationSettings.CreateDefaults(spawnRate, energy, initialFood, playerCount, enemyCount,
            pSpeed, pEnergy, pSearch, pDivision, eSpeed, eEnergy, eSearch, eDivision, mapSize);
        return true;
    }
}
