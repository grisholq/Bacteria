# Читаемость бактерий на игровом поле

## Цель
Игрок различает обе стороны и пищу в плотной группе на общем плане. При приближении видны объём мембраны, блик и внутренние гранулы.

## Критерии
- Сохранить цвета сторон. Внутренний ободок союзников сплошной, врагов сегментированный. Проверить на кадре в оттенках серого.
- Слабый ореол плавно затухает до полной прозрачности. Соседние клетки сохраняют отдельные контуры.
- Тёмно-бирюзовый фон с рассеянным светом и мягким затемнением краёв. Убрать регулярную сетку. Пища различима в центре и у границы.
- Сохранить размеры текстур 96×96 и 1024×1024, масштаб, коллайдеры и поведение. Генерировать при создании мира без новых покадровых операций.

## Структура и стиль
Assets/Scripts/SimulationWorldFactory.cs генерирует текстуры, Assets/Scripts/VisualTokens.cs хранит палитру. Спецификация в spec/. C#, четыре пробела, PascalCase для методов, camelCase для локальных переменных. Пример из генератора
```csharp
Color deep = VisualTokens.FieldDeep;
Color lit = VisualTokens.FieldLit;
```

## Проверка
Unity Test Framework, NUnit в Assets/Tests/Editor. До правок воспроизвести нулевую альфу ореола падающим тестом. Проверить затухание, размеры, разницу ободков и градиент фона. Сравнить кадры до и после на двух масштабах в начале игры и в толпе на Windows и Android.

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -projectPath "C:\Game" -runTests -testPlatform editmode -testResults "C:\Game\test_results.xml" -logFile "C:\Game\test_run.log"
powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Game\build_windows.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Game\build_android.ps1"
```

## Границы
Всегда проверять тесты и сборку. Согласовать новые зависимости или смену рендера. Не менять физику, игровой RNG, интерфейс, анимации и спрайты еды. Не удалять падающие тесты.
