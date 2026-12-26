# Spec: Damage Number Animation — V1

> Archived. Floating damage numbers were removed in `d10d9c9`. See [current hit bar and combat rules](../README_BATTLE_MECHANICS.md).

## Objective
Переделать анимацию цифры урона (`-N`) при попадании по бактерии:
- Цифра появляется маленькой, затем увеличивается до обычного размера.
- Цифра появляется с случайным наклоном ±30°, затем выравнивается до 0°.
- Позиция цифры фиксируется в момент удара (мировая точка) и не следует за движением бактерии; объект не является ребёнком бактерии.
- Анимация реализована через DOTween, добавленный в проект.

Полоска энергии (pill bar) остаётся привязанной к бактерии и не меняется.

## Tech Stack
Unity 6000.5.4f1, C#, URP/2D, встроенный `TextMesh` (LegacyRuntime.ttf), DOTween 1.3.46:
`com.demigiant.dotween` → `https://github.com/nikunjkareliya/com.nktools.dotween-upm.git#v1.3.46`
(UPM-пакет без EDM, только зависимость `com.unity.ugui`; tag `v1.3.46` подтверждён).

## Commands
- Compile check: `& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "C:\Game" -logFile "C:\Game\compile_check.log"`
- Windows build: `powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Game\build_windows.ps1"` (после сборки сообщить версию из `bundleVersion`)
- EditMode UI-тесты через Unity CLI в этой среде не запускаются; логику проверять compile check + сборкой + при необходимости автономным `dotnet`-харнессом.

## Project Structure
- `Packages/manifest.json` — добавить зависимость DOTween.
- `Assets/Scripts/BacteriaSim.Models.cs` — в `Bacterium`: `damagePopupSpawnPos` (Vector2) и `damagePopupSeq` (int, счётчик ударов для перезапуска твинов); заполнять в `TakeDamage` из текущей позиции клетки.
- `Assets/Scripts/BacteriaSim.Rendering.cs` — пул цифр: при новом `damagePopupSeq` убивать предыдущие твины и запускать `DOScale` / `DORotate` через `DG.Tweening`; позиция цифры = точке удара + подъём вверх, без привязки к `bacterium.pos`.
- `Assets/Tests/Editor/BacteriaCombatDamagePopupTests.cs` — тесты на фиксацию позиции удара и инкремент счётчика.

## Code Style
- Существующий стиль: `BacteriaSim.Rendering.cs` держит пулы `TextMesh` в `cellsRoot`, обновляет их в `SyncVisuals`; DOTween вызывается точечно на `Transform`, без новых менеджеров/абстракций.
- Пример: `number.transform.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutBack); number.transform.DORotate(new Vector3(0f, 0f, 0f), 0.35f).SetEase(Ease.OutCubic);`
- Твины явно убиваются при переиспользовании пула и скрытии цифры (`DOTween.Kill(target)`), чтобы не было конфликтов с ручной записью `position`/`localScale`.

## Testing Strategy
- EditMode: расширить `BacteriaCombatDamagePopupTests` (фиксация `damagePopupSpawnPos`, рост `damagePopupSeq`).
- Верификация: Unity compile check exit 0, Windows build exit 0, визуальная проверка в Editor (Play Mode вручную, если доступен).

## Boundaries
- Always: компиляция и Windows-сборка после изменений; доклад версии сборки; не трогать импульс 2 и прочие настройки баланса.
- Ask first: смена параметров анимации (длительность, амплитуда, кривые) после approval спецификации; обновление версии DOTween.
- Never: добавлять лишние менеджеры/зависимости сверх DOTween; менять полоску энергии и логику боя.

## Success Criteria
- При ударе цифра стартует с `scale ≈ 0.2`, за ~0.35 c вырастает до `1` (ease OutBack) и поворачивается со случайного угла `±30°` в `0°`.
- Во время жизни цифры её `x`/`y` не зависят от `bacterium.pos` — только подъём вверх от зафиксированной точки удара.
- Повторный удар по той же клетке перезапускает анимацию без «залипания» старого масштаба/угла.
- DOTween подключён через `Packages/manifest.json`, проект компилируется и собирается без ошибок.

## Out of Scope (Deferred)
- Анимация полоски энергии, вспышки урона и всплывающих чисел лечения.
- Замена `TextMesh` на TextMeshPro.

## Open Questions
Нет — выбор по фиксации позиции, DOTween и случайному наклону подтверждён пользователем.
