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

### Тест производительности

В стартовом меню наведите указатель на «Запустить тест производительности» или нажмите эту кнопку. Выберите ×1, ×2 или ×3 для немедленного старта. Escape или нажатие вне панели закрывает выбор. Профиль Benchmark_v3 использует seed 67321, поле 50×50, по 75 клеток каждой стороны на своих половинах и 1000 порций еды. Клетки начинают с 90% энергии. Максимальный шанс деления 12%. Каждую игровую секунду появляется 80 порций по 40 энергии с учётом лимита 1200. Замер начинается сразу после создания мира без прогрева и длится 1000 шагов (20 игровых секунд). При достаточной производительности это 20 секунд при ×1, 10 при ×2 или около 6,7 при ×3. Переключение скорости начинает тест заново. В строках контрольных точек alive означает число живых клеток, births и deaths — накопленные рождения и смерти, available — порции с положительной энергией без едока. При низкой частоте кадров тест может идти дольше. Оставьте окно активным и не меняйте разрешение.

Счётчик на экране показывает FPS последнего кадра. Обычные строки `FPS:` усредняют кадры примерно за секунду. В том же журнале ищите `BENCHMARK START`, `BENCHMARK MEASURE`, контрольные суммы каждые 500 шагов и блок `PERFORMANCE BENCHMARK`. Отмена, смена разрешения или потеря фокуса завершают прогон с `BENCHMARK ABORTED` без обновления истории.

Средний FPS равен числу полных кадров за время измерения, делённому на их суммарную длительность. Минимум и максимум относятся к полным секундным интервалам. Для 1% Low и 0,1% Low берётся обратная величина среднего времени самых медленных кадров в этой доле, с округлением их числа вверх. Клетки и еда измеряются в миллисекундах на шаг. Визуализация включает обновление визуальных таймеров и синхронизацию спрайтов на CPU. Время GPU отдельно не измеряется. Источник выделений памяти указан в поле allocations. Значение frame означает счётчик Unity по кадрам, main-thread — счётчик основного потока, N/A — данных нет. Сборки мусора учитываются по счётчику поколения 0. Прочерк означает отсутствие данных или неопределённый процент.

Окно результатов сравнивает текущую сборку с последним замером предыдущей протестированной версии. До первого обновления доступно сравнение с предыдущим запуском этой же версии. В логе также сохраняется сравнение с последним запуском. При разных условиях или несовпадающих контрольных суммах проценты скрыты. Для оценки разброса повторяйте замер несколько раз. Смена сценария требует смены его идентификатора.

Две последние протестированные версии хранятся отдельно для каждой скорости в `Application.persistentDataPath/Benchmark_v3-1x.json`, `Benchmark_v3-2x.json` и `Benchmark_v3-3x.json`. Редактор добавляет суффикс `-editor`. Результаты v1 и v2 остаются в отдельных файлах. Для автоматической проверки выполните `& "C:\Game\Builds\Windows\BacteriaEvolutionSim.exe" -benchmarkRuns 2 -benchmarkSpeed 3`. Игра завершится самостоятельно. Для этих запусков используется суффикс `-auto`. Для оценки скорости используйте видимое окно и одинаковые условия.

### События игры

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
