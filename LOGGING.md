# Game Logging System

**Location:** `Assets/Scripts/GameLogger.cs`

## Log File Location

- **Persistent data path:** `Application.persistentDataPath/Logs/`
- **Windows:** `%APPDATA%\..\LocalLow\<Company>\<Product>\Logs\`
- **File pattern:** `game_<yyyyMMdd_HHmmss>.log`
- **Example:** `C:\Users\<user>\AppData\LocalLow\<Company>\<Product>\Logs\game_20261220_143000.log`

## Initialization

- Called once from `BacteriaSim.Awake()` via `GameLogger.Initialize()`
- Creates the `Logs` directory under persistent data path if it doesn't exist
- Auto-flushes writes for real-time logging

## Logged Events

| Event | Method | When logged |
|-------|--------|-------------|
| Session start/end | `Log()`, `Shutdown()` | At session boundaries |
| Bacterium battles | `LogBattle(a, b, dmgA, dmgB)` | On collision damage |
| AI decisions | `LogDecision(cell, decision, reason)` | On intent change (ATTACK/FLEE/IDLE) |
| Cell division | `LogDivision(parent, child)` | When cell splits |
| Cell death | `LogDeath(cell, cause)` | When energy ≤ 0 |
| Cell spawn | `LogSpawn(type, pos, teamId)` | When bacterium spawns |
| Unity version/platform | `Initialize()` | At session start |

## Log Format

```
[HH:mm:ss.fff] <message>
```

Example entries:
```
[14:30:05.123] BATTLE: Team0 vs Team1 | Dmg: 12.5/8.3 | Energy: 50.2/45.7 -> 37.7/37.4
[14:30:05.125] DECISION: Team0 ID123 -> ATTACK (chance=0.75) | Energy: 50.0 | Pos: {x: 12.5, y: 8.3}
[14:30:05.130] DIVISION: Team0 ParentID456 -> ChildID789 | Energy: 65.4/32.7
[14:30:05.135] DEATH: Team1 ID101 | Cause: energy_depleted | Age: 12.5s | Pos: {x: -3.2, y: 7.1}
```

## Usage Examples for Agents

```csharp
// Log a battle event
GameLogger.LogBattle(bacteriumA, bacteriumB, damageA, damageB);

// Log an AI decision
GameLogger.LogDecision(bacterium, "ATTACK", $"chance={chance:P0}");

// Log a death event
GameLogger.LogDeath(bacterium, "energy_depleted");

// Log a spawn event
GameLogger.LogSpawn("bacterium", new Vector2(x, y), teamId);
```

## Accessing Logs for Debugging

1. **Play mode:** Open the log file from the persistent data path
2. **Builds:** Logs are written to the build's persistent data directory
3. **Editor:** `GameLogger.Shutdown()` closes the file on scene/unload

## Key Methods

- `GameLogger.Initialize()` — Initialize logging (called auto-magically in Awake)
- `GameLogger.Log(message)` — Log a string message
- `GameLogger.LogFormat(format, args)` — Log a formatted string
- `GameLogger.LogBattle(a, b, dmgA, dmgB)` — Log battle damage events
- `GameLogger.LogDecision(cell, decision, reason)` — Log AI decisions
- `GameLogger.LogDivision(parent, child)` — Log division events
- `GameLogger.LogDeath(cell, cause)` — Log death events
- `GameLogger.LogSpawn(type, pos, teamId)` — Log spawn events
- `GameLogger.Shutdown()` — Close and flush the log file