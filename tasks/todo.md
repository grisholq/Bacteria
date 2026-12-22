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
