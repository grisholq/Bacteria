# Tasks: Ally-Aware Wander

- [ ] Task 1: Add Test Framework package and test/runtime asmdefs
  - Acceptance: `com.unity.test-framework: 1.4.6` in manifest; asmdefs valid
  - Verify: project opens, build succeeds
  - Files: `Packages/manifest.json`, `Assets/Scripts/Wander/BacteriaSim.Wander.asmdef`, `Assets/Tests/Editor/BacteriaSim.EditorTests.asmdef`

- [ ] Task 2: Write failing EditMode tests for `WanderDirectionSelector.Choose`
  - Acceptance: tests compile and fail on missing API
  - Verify: focused test command reports RED
  - Files: `Assets/Tests/Editor/WanderDirectionSelectorTests.cs`

## Checkpoint: Test foundation
- [ ] Package resolves, tests compile, RED confirmed

- [ ] Task 3: Implement pure chooser
  - Acceptance: 12 candidates, radius 6.0, self excluded, fewer allies favoured, no-ally randomness preserved
  - Verify: focused suite GREEN
  - Files: `Assets/Scripts/Wander/WanderDirectionSelector.cs`

- [ ] Task 4: Wire chooser into `UpdateMovement` wander branch
  - Acceptance: food branch unchanged, selector called on wander timer only
  - Verify: full suite passes, build exit 0, manual play check
  - Files: `Assets/Scripts/BacteriaSim.cs`

## Checkpoint: Complete
- [ ] All tests pass, build clean, behavior verified

## Живая чашка Петри — предложено

Для каждой задачи с изменениями запустить EditMode по PROJECT_INDEX.md и build_windows.ps1. Пути относительно Assets/Scripts. Каждая задача малая, 1–2 файла.

- [ ] V1. Без зависимостей. Снять старт, кормление и плотный бой на двух масштабах. В tasks/plan.md записать настройки и время кадра. Проверить наличие шести кадров и воспроизводимость условий.
- [ ] V2 после V1. SimulationWorldFactory.cs, VisualTokens.cs. Различить стороны сплошным и сегментированным внутренним кольцом. На обесцвеченном общем плане опознать обе стороны и пищу.
- [ ] Контроль V1–V2. Сравнить шесть кадров, проверить тесты и сборку.
- [ ] V3 после V2. SimulationWorldFactory.cs. Смягчить контраст фона, выделить край чашки. Проверить видимость еды у края и в центре на обоих масштабах.
- [ ] V4 после V2. BacteriaSim.Rendering.cs, VisualTokens.cs. Развести вспышку урона и растяжение при делении. Проверить в замедленной записи одновременных событий, что контур возвращается к исходному и коллайдер неизменен.
- [ ] Контроль V3–V4. Просмотреть плотный бой, проверить тесты и сборку.
- [ ] V5 после V3–V4. UiFactory.cs, VisualTokens.cs. Выделить эффект улучшения и цену. Проверить все семь карточек на телефоне и ПК без обрезки текста.
- [ ] V6 после V5. tasks/plan.md. Повторить V1 на обеих платформах. Сравнить p95 времени кадра в трёх прогонах при одинаковой популяции. Зафиксировать регрессии.
- [ ] Контроль V5–V6. Подтвердить читаемость всех сцен, отсутствие устойчивого роста p95, успешные тесты и сборки Windows и Android.
V2–V3. Проверить спад альфы, рисунок колец, размеры и яркость фона в CellContrastTests.cs. Сравнить текстуры до и после, затем проверить сборки.
V2–V3. Текстуры обновлены. EditMode 28/28, Windows собран. Android исключён по просьбе пользователя. Визуальная проверка в игре остаётся открытой.
- [ ] microlife — Размытые палочки, изогнутые волокна и светящаяся пыль. Приближение сохраняет мягкие края. Проверка по spec/SPEC-microlife.md. Файл LivingBackground.cs, общий тест CellContrastTests.cs. Зависимости по карте.
- [ ] currents — Соседние объекты плавно дрейфуют вместе, свет меняется без скачков. Пауза останавливает течение. Проверка по spec/SPEC-currents.md. Файл LivingBackground.cs, общий тест CellContrastTests.cs. Зависимости по карте.
- [ ] parallax — При сдвиге камеры дальний план смещается сильнее ближнего в мировых координатах. Рамка неподвижна. Проверка по spec/SPEC-parallax.md. Файл LivingBackground.cs, общий тест CellContrastTests.cs. Зависимости по карте.
- [ ] food-glow — Под плотной группой еды появляется мягкий свет. Одиночная еда его не создаёт. После исчезновения группы свет гаснет. Проверка по spec/SPEC-food-glow.md. Файл LivingBackground.cs, общий тест CellContrastTests.cs. Зависимости по карте.
- [ ] depth (первый, без зависимостей) — SimulationWorldFactory.cs, CellContrastTests.cs. Проверить покрытие 70 единиц и контраст по SPEC-depth.
Все пять модулей реализованы. EditMode 29/29, Windows собран. Проверены кадры Unity Library/Backdrop5.png и Library/Backdrop15.png. Остались проверка в бою и профилирование.
- [x] V2 ядра и мембраны: отдельный спрайт, три уровня энергии, анимации, повторное использование рендеров, затухание при гибели. EditMode и Windows.
V2: 31/31 EditMode, Windows собран, просмотрены два контрольных кадра Library/CellV2-wide.png и Library/CellV2-detail.png. Профилирование в массовом бою открыто.
- [x] Взаимодействия по SPEC-interactions.md. Проверить привязку к событиям, затухание и сброс, кадры и сборку.
- [x] Интерфейс по SPEC-interface.md. Превью, шкалы и значки, выделение изменений, действия, HUD. Кадры, EditMode и сборка.
- [x] Разгон, торможение, деление и пропорции клеток по SPEC-acceleration.md. EditMode 38/38, Windows собран.
- [x] Круглая форма обеих сторон и вытягивание до 5% вдоль скорости. Проверен возврат к кругу, EditMode 38/38 и Windows.
- [x] Вытягивание до 16% без вращения. Проверены диагональ, смена курса и остановка. 39/39 EditMode, Windows собран.
- [x] Карта 125×125. Проверены координаты старта и подкреплений, четыре угла, декор и подсветка пищи. 40/40 EditMode, сборка Windows.
- [ ] Предложения по фону из раздела «Расширение поля и план фона» — зоны, освещение, следы, смешивание света и замеры.

## Фон микромира V2
- [ ] Зоны, мембрана, глубина, пузырьки и преломление видны в Unity.
- [ ] Группы пищи на стыке светятся, течения и волны затухают.
- [ ] EditMode и сборка Windows проходят.
