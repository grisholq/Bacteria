# Spec Delta: Damage Popup V2 & Battle Bar Color

> Archived. Floating damage numbers were removed in `d10d9c9`. See [current hit bar and combat rules](../README_BATTLE_MECHANICS.md).

Status: archived
Base: `spec/SPEC-damage-number-animation.md` (implemented in 0.1.1.16 / 0.1.1.17)

## Objective
Отвязать цифры урона от конкретных бактерий, чтобы прошлые удары не пропадали при новых, и подправить визуал/физику боя по правкам пользователя.

## Current Behavior
- `Assets/Scripts/BacteriaSim.Rendering.cs`: пул поп-апов индексируется по `i` из `bacteria` (`damageNumbers[i]`, `damagePopupSeqs[i]`); nueva серия `damagePopupSeq` и `dying` убивают прошлую цифру.
- Заливка HP-бара: `EnergyColor(fraction)` (красный → янтарный → мятный).
- `DamageBarWidth = 1.428f`, `DamageBarHeight = 0.17f`, `DamageBarPadding = 0.03f`.
- Подъём цифры: `rise * 0.26f`; стартовый наклон `±20–40°` → `0°` за 0.5 с `OutQuad`.
- `BacteriaCombat.cs:99`: `impulseMagnitude = 2f`; `PROJECT_INDEX.md:75` = `2`.

## New Behavior
1. **HP-бар при битве**: `barFill.color` = `bacterium.baseColor` (синий `VisualTokens.PlayerCytoplasm` для игрока, красный `VisualTokens.EnemyCytoplasm` для врага) с `alpha`; остальные слои бара (тень, фон, подсветка потерь) без изменения логики.
2. **Размер бара** (последовательно):
   - ширина −20%: `1.428f * 0.8f`;
   - затем весь бар −15%: итоговая ширина `1.428f * 0.8f * 0.85f = 0.97104f`, высота `0.17f * 0.85f = 0.1445f`, отступ `0.03f * 0.85f = 0.0255f`.
3. **Движение цифры +40%**: путь подъёма `rise * 0.364f` (0.26 × 1.4).
4. **Стартовый угол**: `Random.Range(-180f, 180f)` → `0°` (`DOLocalRotate`, 0.5 с, `Ease.OutQuad`).
5. **Импульс отталкивания +25%**: `impulseMagnitude = 2.5f` (`BacteriaCombat.cs:99`), `PROJECT_INDEX.md:75` = `2.5`.
6. **Независимые цифры урона**:
   - Событие удара создаётся в `BacteriaSim.HandleBacteriaCollision` сразу после `combat.HandleCollision` для обеих клеток: фиксированная мировая точка удара, `-N`, цвет команды (`baseColor`), длительность `0.7f`.
   - `BacteriaRenderSystem` держит отдельный пул поп-апов, не привязанный к индексу/жизни бактерии; каждый поп-ап живёт своим таймером (`Time.deltaTime`), имеет собственные DOTween `DOScale` (0.2 → 1, 0.35 с, OutBack) и `DOLocalRotate` (случайный −180..180° → 0°, 0.5 с, OutQuad), подъём на `rise * 0.364f` и затухание к концу lifetimes.
   - Несколько ударов одной и той же пары клеток создают несколько одновременных цифр; прошлые не исчезают при новом ударе, при division/смерти клетки или при переиспользовании слота пула; по истечении своего таймера твины убиваются, объект возвращается в пул.
   - HP-бар остаётся привязанным к клетке (`damagePopupTimer`).

## Success Criteria
- При серии быстрых ударов двух клеток одновременно видны все цифры, пока каждая не отживёт 0.7 с.
- Цифра не привязана к движению или смерти клетки; позиция фиксирована в точке удара, подъём +40%.
- Наклон стартует в полном диапазоне −180..+180° и возвращается к 0°.
- Заливка HP-бара совпадает с базовым цветом команды; размеры бара уменьшены последовательно на 20% и 15%.
- Импульс 2.5; остальные балансные значения не тронуты.

## Boundaries
- Always: RED→GREEN тесты для чистой логики; Unity compile check exit 0; Windows-сборка exit 0 + сообщить версию.
- Ask first: новые зависимости, изменение других балансных параметров.
- Never: трогать активный `BacteriaCombat` коолдаун/урон, камеру, HUD скорости/паузы, dead-code `BacteriaPhysics.cs`.

## Out of Scope (Deferred)
- Отвязка HP-бара от клетки (бар остаётся по-прежнему на клетке).
- Изменение цвета текста цифры (остаётся `accent`).

## Open Questions
- Шаг −15% ко всему бару применён сразу после −20% ширины в этой правке (итог ×0.68 по ширине, ×0.85 по высоте); если это следующий отдельный шаг — сказать.
