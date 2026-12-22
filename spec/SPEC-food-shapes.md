# food-shapes — обычная еда

Status: implemented

Первый модуль [карты](capability-map.md). Игрок узнаёт еду издалека и различает форму вблизи. Ранее три оттенка использовали один круглый силуэт.

Шесть равновероятных форм — круглая капля, овал, сдвоенная капля, скруглённый треугольник, неровный кусочек и вытянутая гранула. Общие признаки — полупрозрачная зелёная оболочка, яркая сердцевина, мягкий ореол и слабая пульсация. При поглощении сохранить форму кусочка. Свечение скоплений остаётся отдельным слоем.

В Unity 2D использовать существующие генератор спрайтов SimulationWorldFactory, BacteriaFoodSystem, BacteriaRenderSystem и CellEffects в Assets/Scripts. C#, четыре пробела, имена методов PascalCase. Генерировать текстуры один раз. Форма не влияет на энергию, физический радиус, выбор цели или частоту появления.

Проверить шесть разных силуэтов, видимость ореола, одинаковую энергию при равной исходной ценности и повторяемость генерации в Assets/Tests/Editor. На Windows проверить два масштаба камеры, контраст с фоном и поглощение. Новые зависимости и смену рендера согласовать отдельно.

## Команды проверки для трёх модулей

~~~powershell
& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -projectPath "C:\Game" -runTests -testPlatform EditMode -testResults "C:\Game\test_results.xml" -logFile "C:\Game\test_run_food.log"
powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Game\build_windows.ps1"
~~~
