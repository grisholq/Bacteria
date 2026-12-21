# Implementation Plan: Ally-Aware Wander

Source spec: `spec/SPEC-ally-aware-wander.md`

## Overview
Add a weighted wander chooser that biases a bacterium toward nearby space with fewer allies. Pure chooser lives in a small runtime asmdef; `BacteriaSim.cs` calls it only when no food is found. EditMode tests use the approved Test Framework package.

## Architecture Decisions
- New `WanderDirectionSelector` is pure/static, so it can be unit-tested without instantiating `BacteriaSim`.
- A dedicated runtime asmdef under `Assets/Scripts/Wander/` lets the test assembly reference it; existing scripts stay in `Assembly-CSharp` and can use it via auto-reference.
- 12 candidate angles around current heading; ally count within 6.0 units of a forward probe point; weight `1 / (1 + allies)`; random weighted pick via `SimulationRandom`.
- No new serialized config; constants live in the selector.

## Task List

### Phase 1: Test foundation
- [ ] Task 1: Add Test Framework package and test/runtime asmdefs.
  - Acceptance: `com.unity.test-framework: 1.4.6` in manifest; both asmdef files present and valid.
  - Verify: Unity opens project without package errors; build succeeds.
  - Files: `Packages/manifest.json`, `Assets/Scripts/Wander/BacteriaSim.Wander.asmdef`, `Assets/Tests/Editor/BacteriaSim.EditorTests.asmdef`

- [ ] Task 2: Write failing EditMode tests for the chooser contract.
  - Acceptance: tests compile and fail because `WanderDirectionSelector.Choose` is missing.
  - Verify: focused test command exits with failures naming the missing API.
  - Files: `Assets/Tests/Editor/WanderDirectionSelectorTests.cs`

### Checkpoint: Test foundation
- [ ] Package resolves, tests compile, RED state confirmed.

### Phase 2: Core behavior
- [ ] Task 3: Implement pure chooser, make tests GREEN.
  - Acceptance: 12 candidates, ally radius 6.0, self excluded, lower ally count wins more often, empty case still varies.
  - Verify: focused suite passes.
  - Files: `Assets/Scripts/Wander/WanderDirectionSelector.cs`

- [ ] Task 4: Wire chooser into `UpdateMovement` wander branch.
  - Acceptance: food branch untouched; wander branch calls selector on timer only; existing timer cadence preserved.
  - Verify: full EditMode suite passes; Windows build exit 0.
  - Files: `Assets/Scripts/BacteriaSim.cs`

### Checkpoint: Core complete
- [ ] Tests pass, build clean, manual play shows teams spreading without clumping.

## Risks and Mitigations
| Risk | Impact | Mitigation |
|------|--------|------------|
| asmdef breaks scene script references | High | Keep existing scripts in predefined assembly; new asmdef only wraps new pure helper. |
| 12×N scan cost | Medium | Run only on wander timer; squared distances; no allocations. |
| Bias too strong, looks deterministic | Medium | Weighted random with `1/(1+allies)`; empty/no-ally case still varies. |
| Package version mismatch | Low | Pinned 1.4.6, compatible with Unity 2019.2+ per official registry/docs. |

## Open Questions
None.

## Визуал «Живая чашка Петри» — предложение

Цель — на общем плане сразу различать стороны и пищу, вблизи видеть жизнь клетки. Гипотезы проверить на кадрах игры. Сохранить процедурные спрайты, палитру VisualTokens и физику. Детали запекать при создании спрайтов. Анимировать только изображение.

1. V1–V2. Сравнить исходный и новый кадры в оттенках серого. Проверить читаемость в толпе.
2. V3–V4 после V2, независимо друг от друга. Проверить фон и события в записи боя.
3. V5–V6. Согласовать интерфейс с полем и сравнить время кадра на Windows и Android.

Риски — наложение свечения и нагрузка при массовом делении. Ограничить яркость и число эффектов. До реализации согласовать стиль и выбрать тестовый телефон. Критерии и проверки в tasks/todo.md.

V2–V3 по SPEC-cell-contrast. Проверить текстуры через Unity EditMode до и после изменения общего генератора. Затем сборки Windows и Android последовательно.

## Живой микромир
Порядок по spec/capability-map.md. Сначала depth в SimulationWorldFactory, затем общий пул декора LivingBackground для microlife, currents и parallax. Независимый food-glow обновляет фиксированную сетку по данным Food. Контроль после глубины, движения и интеграции — EditMode, затем Windows. Проверить рамку при 21:9, контраст и отсутствие накопления объектов. Только Windows.
V2 бактерий. Сначала отдельная текстура ядра и цвет энергии, затем деформации и дрейф внутри существующего пула. Тесты через Sync, кадры на двух масштабах, сборка Windows.
Взаимодействия. Сначала тесты и общий пул временных спрайтов, затем питание и разделение, контакт и гибель, созревание. Проверить события в EditMode, кадры Unity и сборку Windows.
Интерфейс V1. Сначала uGUI и настройки, затем общий визуал HUD и панели осмотра. Проверить клавиатуру, разрешения, EditMode и Windows.
Разгон. Проверить старт и разворот в UpdateMovement, убрать множитель и зависимость формы от скорости. EditMode и Windows.
Проверить форму в покое, на малой и большой скорости, затем обновить рендер и превью. EditMode и Windows.

## Следующая версия фона
1. Усилить глубину дальнего плана размытыми силуэтами колоний и мягкими тенями. Проверить контраст клеток и пищи в центре и на краях.
2. Связать движение пыли и волокон с локальным течением от быстро движущихся клеток. Проверить затухание следа и паузу.
3. Сгладить подсветку скоплений еды на границах участков. Проверить перемещение группы через стык.
4. Сравнить одинаковые сцены в массовом бою на двух масштабах, измерить p95 времени кадра в Windows.

## Расширение поля и план фона
Сначала разделить размеры карты и зоны появления в BacteriaSim.cs. Затем адаптировать покрытие декором и сетку подсветки LivingBackground.cs. Проверить центр и углы в Unity и собрать Windows. Дополнительные художественные изменения ниже — предложения.

1. Сделать центр бирюзовым, края сине-фиолетовыми, добавить на глубине полупрозрачные колонии. Проверить, что пища видна во всех зонах.
2. Привязать медленные блики к течениям. Проверить, что яркость меняется плавно на паузе и после возобновления.
3. Отклонять пыль и волокна рядом с быстрыми клетками. След должен затухать за секунду. Проверить в плотной группе.
4. Смешивать свет соседних скоплений пищи на стыке участков. Проверить переход через границу.
5. Сравнить время кадра p95 на двух масштабах в массовом бою и отрегулировать плотность декора.

## Фон микромира V2
1. Независимые текстуры зон, мембраны, колоний и пузырьков. Шейдер воды в Resources. Проверка контраста и загрузки.
2. Поверх слоёв — подсветка перекрывающихся групп, локальные течения и пул волн с подписками BacteriaSim. Проверить затухание, сброс и границу сетки.
3. Проверить кадры в Unity, полный EditMode и Windows. Риск перегрузки ограничить числом волн и локальным поиском.
