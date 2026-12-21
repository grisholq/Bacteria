# Spec Delta — фон микромира V2
На поле 125×125 усилить ощущение глубины, сохранив различимость клеток и еды. Сейчас есть общий градиент, дрейф и подсветка внутри отдельных квадратов.
В Unity 6 добавить три цветовые зоны, полупрозрачные колонии и волокна, преломление, пузырьки, мембрану по периметру. Движение отклоняет частицы, удары и гибель дают затухающую рябь. Группа из трёх частиц еды светится и на стыке секторов.
В Assets/Scripts сохранить стиль LivingBackground.Tick и независимость от RNG симуляции. Пулы ограничены, при рестарте очистить следы. Не менять камеру, физику, спавн, HUD. Смена рендера требует отдельного решения. Android исключён.
Проверка NUnit в Assets/Tests/Editor, кадры центра и границы, Windows. Из C:\Game выполнить Unity.exe -batchmode -nographics -projectPath C:\Game -runTests -testPlatform editmode -testResults C:\Game\Library\water.xml и Unity.exe -batchmode -quit -nographics -projectPath C:\Game -executeMethod BuildScript.BuildWindows64.
