# Живой микромир — утверждённая карта

| Порядок и модуль | Результат | Зависимости |
|---|---|---|
| 1 [depth](SPEC-depth.md) | Бирюзовая среда, органические структуры, цветовые зоны, размытие дальнего плана | Нет |
| 2 microlife | Дрейфующие микроорганизмы, волокна и светящиеся частицы | depth |
| 3 currents | Течения, движение частиц и переливы освещения | microlife |
| 4 parallax | Смещение слоёв на разных скоростях при движении камеры | depth, microlife, currents |
| 5 food-glow | Мягкое динамическое свечение скоплений пищи | depth, данные о пище |

Порядок реализации соответствует номерам. Все этапы для Windows. Игровая физика и баланс остаются прежними.

## Еда и мутаген — утверждённые этапы

| Порядок и модуль | Результат | Зависимости |
|---|---|---|
| 1 [food-shapes](SPEC-food-shapes.md) | Шесть форм обычной еды | Существующая еда |
| 2 [mutagen](SPEC-mutagen.md) | Отдельный тип объекта и один временный бонус | food-shapes |
| 3 [mutagen-ui](SPEC-mutagen-ui.md) | Свечение и показ эффекта при выборе | mutagen |

## Выживание колоний — Windows

| Порядок и модуль | Результат | Зависимости |
|---|---|---|
| 1 [hidden-border](SPEC-hidden-border.md) | Невидимые стены | Карта |
| 2 [fertility](SPEC-fertility.md) | Локальное истощение и восстановление | Питание |
| 3 [dormancy](SPEC-dormancy.md) | Спячка и пробуждение | Зрение, питание, бой |
| 4 [spores](SPEC-spores.md) | Восстановление колонии из спор | Гибель, питание, fertility |
| 5 [population](SPEC-population.md) | Состав и вымирание команд | dormancy, spores |

### Общие условия пяти спецификаций

Unity 6000.5.4f1, C#, Unity Test Framework 1.4.6. Реализация в Assets/Scripts, тесты NUnit в Assets/Tests/Editor, параметры в BalanceConfig. Сохранять формат проекта, PascalCase для методов, camelCase для полей. Пример из BacteriaSim.cs — `float energyCost = balanceConfig.baseMaintenanceCost + cell.TraitCostPerSecond;`.

Всегда использовать время симуляции и SimulationRandom, проверять диапазоны параметров, очищать состояние при перезапуске и повторном использовании объектов. Пауза замораживает таймеры. Проверять обе команды, границы порогов и полный цикл восстановления. Согласовывать новые зависимости и смену условий победы. Не менять сторонние пакеты, не отключать тесты, не коммитить без запроса.

Проверка из корня проекта в PowerShell при закрытом редакторе

```powershell
$p = Start-Process -WindowStyle Hidden -Wait -PassThru 'C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath C:\Projects\Game -runTests -testPlatform editmode -testResults C:\Projects\Game\Logs\ecosystem.xml -logFile C:\Projects\Game\Logs\ecosystem.log'
if ($p.ExitCode -ne 0) { throw 'EditMode failed' }
git diff --check -- Assets spec
graphify update .
.\build_windows.ps1
```

Перед сборкой проверить TimeScale после тестов. Проверить запуск Builds/Windows/BacteriaEvolutionSim.exe, внешний вид карты, показатели команд и перезапуск. Зафиксировать версию из журнала сборки.
