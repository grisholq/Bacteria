# Анимация цифры урона (DOTween)

- [x] Task 1: Подключить `com.demigiant.dotween` v1.3.46 через git URL в `Packages/manifest.json`.
  - Acceptance: Unity резолвит пакет, `DG.Tweening` доступен, compile check exit 0.
  - Verify: Unity batchmode compile check — exit 0, `packages-lock.json` содержит `com.demigiant.dotween@f58e05840554`.
  - Files: `Packages/manifest.json`, `Packages/packages-lock.json`.
- [x] Task 2: Зафиксировать точку удара и счётчик в `Bacterium.TakeDamage` (тесты сначала).
  - Acceptance: `damagePopupSpawnPos` = позиция клетки на момент урона, `damagePopupSeq` растёт на каждый удар; существующий тест `TakeDamage` проходит.
  - Verify: RED 1 PASS / 2 FAIL → GREEN 3/3 PASS (автономный dotnet-харнесс), compile check exit 0.
  - Files: `Assets/Scripts/BacteriaSim.Models.cs`, `Assets/Tests/Editor/BacteriaCombatDamagePopupTests.cs`.
- [x] Task 3: DOTween-анимация цифры и тени в `BacteriaSim.Rendering.cs`.
  - Acceptance: старт `scale 0.2`, рост до `1` (0.35 s, OutBack); старт `rotation.z ±30°` → `0°` (OutCubic); позиция от `damagePopupSpawnPos` + подъём; твины убиваются при переиспользовании/скрытии; полоска энергии не изменена.
  - Verify: Unity compile check exit 0, Windows-сборка exit 0, версия 0.1.1.15.
  - Files: `Assets/Scripts/BacteriaSim.Rendering.cs`.

## Checkpoint: Complete
- [x] Compile check exit 0, Windows-сборка exit 0, все критерии спецификации выполнены; визуально в Play Mode не проверялось.

# Еда и мутаген

- [x] food-shapes. В EditMode проверены шесть силуэтов, цвет, ореол и повторяемость по фиксированному зерну.
- [x] mutagen. Проверены появление, потребление, характеристики, обновление, истечение, пауза и разделение.
- [x] mutagen-ui. Проверки интерфейса и предметов прошли. Полный EditMode 59/62, прежние три сбоя CellContrastTests. Windows x64 собран и запущен. Свечение видно у обеих команд. Таймер проверен в EditMode. Второй масштаб вручную не проверен.

## Разворот за 0,3 с и разгон за 0,5 с

- [x] На старой реализации 11 проверок выявили расхождения.
- [x] В BacteriaMovement разделены разгон и поворот. Движение 14/14, полный EditMode 54/57. Остались три прежних сбоя CellContrastTests.
- [x] Собран Windows x64.

## Разгон за 0,6 с

- [x] В MovementAccelerationTests и BacteriaMovementTests воспроизведены 7 расхождений до изменения.
- [x] В BacteriaMovement, IBacteriaMovement, BacteriaSim.Models и BacteriaDivision оставлен единый расчёт ускорения. Тесты движения прошли 11/11. Полный EditMode 51/54, три прежних сбоя CellContrastTests.
- [x] Windows x64 собран через BuildScript.BuildWindows64. Проверены исполняемый файл, UnityPlayer.dll и Assembly-CSharp.dll.

## Карточка клетки V2

- [x] BacteriaDivision и FoodVariantTests. Прогноз при 74 и 8 равен 23,1 и совпадает с делением в EditMode.
- [x] Представление, HUD, рендер и система инспекции. В EditMode проверены оба режима, еда, бонус, статусы и доступность деления.
- [x] Камера и ввод. В EditMode проверены сброс слежения, границы, масштаб и сохранение слежения в состоянии деления.
- [x] EditMode 71/74, три прежних сбоя CellContrastTests. Windows 0.1.5 собран. В Unity проверены рендеры обоих режимов при 1920×1080, 1280×720, 1440×1080 и 1024×768. Ввод в запущенной игре вручную не проверялся.

## Damage Popup V2

- [x] Task 1: `DamagePopupState` в `BacteriaSim.Models.cs` + EditMode-тесты (RED→GREEN).
  - Acceptance: несколько поп-апов сосуществуют, каждый живёт 0.7 с независимо, `Clear` деактивирует все.
  - Verify: RED→GREEN тесты, compile check.
  - Files: `Assets/Scripts/BacteriaSim.Models.cs`, `Assets/Tests/Editor/BacteriaDamagePopupStateTests.cs`.
- [x] Task 2: Событие удара в `BacteriaSim.HandleBacteriaCollision` и независимый пул цифр в `BacteriaSim.Rendering.cs`.
  - Acceptance: каждый удар создаёт отдельную цифру; прошлые не исчезают при новых ударах/смерти; твины убиваются по истечении срока и в `ClearPools`; таймер на `Time.deltaTime`.
  - Verify: compile check, Windows-сборка.
  - Files: `Assets/Scripts/BacteriaSim.cs`, `Assets/Scripts/BacteriaSim.Rendering.cs`.
- [x] Task 3: Правки параметров: цвет HP-бара `baseColor`, размер ×0.8 затем ×0.85, подъём ×1.4, наклон −180..+180°, импульс ×1.25, `PROJECT_INDEX.md`.
  - Acceptance: константы и тесты совпадают, сборка exit 0, версия сообщена.
  - Verify: тесты констант, compile check, Windows-сборка.
  - Files: `Assets/Scripts/BacteriaSim.Rendering.cs`, `Assets/Scripts/BacteriaCombat.cs`, `Assets/Tests/Editor/BacteriaDamagePopupStateTests.cs`, `PROJECT_INDEX.md`.
