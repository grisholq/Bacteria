# Битва mechanics implementation summary

## Что было сделано:

### 1. Переименование радиусов
- `foodSearchRadius` → `detectionRadius` — радиус, в пределах которого клетка notice любые объекты (еду, врагов)
- `playerFoodSearchRadius` → `playerDetectionRadius`
- `enemyFoodSearchRadius` → `enemyDetectionRadius`

### 2. Новые поля в модели Bacterium
- `detectionRadius` — radius for noticing objects
- `wantToAttack` — whether cell currently wants to attack
- `postImpulseFleeTimer` — timer after impulse collision (0.3s) determining flee vs attack

### 3. Логика битвы (Battle mechanics)

**Поток битвы:**

1. **Обнаружение врага**: Клетка находит ближайшего врага в радиусе `detectionRadius`

2. **Решение атаковать**: Случайная проверка с учетом энергии:
   - При 0 энергии: 30% шанс атаковать
   - При полной энергии: 100% шанс атаковать
   - Формула: `Mathf.Lerp(0.3f, 1.0f, energyFraction)`

3. **Движение**: Если решает атаковать — движется к врагу

4. **Столкновение**: При приближении менее 0.3f единиц:
   - Наносит урон обеим клеткам: `damage = max(1, attack - defense)`
   - Энергия служит здоровьем
   - Применляет импульс: обе клетки отталкиваются от elkaar в стороны

5. **После импульса** (timеr 0.3 сек):
   - Клетка пересматривает решение: продолжить атаку или убегать
   - Снова случайная проверка с учетом текущей энергии

### 4. Изменения в обновлении bacteria (UpdateBacteria)
- Битва вызывается после проверки деления
- Обрабатывается таймер pós-impulse
- Интегрируется с движением через UpdateMovement

### Файлы, измененные:
- `Assets/Scripts/BacteriaSim.Models.cs` — н поля модели
- `Assets/Scripts/BacteriaSim.cs` — основная логика битвы и переименование полей
- `Assets/Scripts/BalanceConfig.cs` — переименований не требовалось