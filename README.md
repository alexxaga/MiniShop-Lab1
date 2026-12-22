# MiniShop — лабораторная работа № 1
**Оптимизация проекта и разработка модульных тестов.** C# / .NET 8 / xUnit / Moq / Coverlet.

## Запуск в VS Code (Bash)
Открой папку MiniShop, в которой лежит MiniShop.sln. Нужен .NET SDK 8 (или совместимый SDK с доступной средой выполнения .NET 8), Git Bash на Windows либо Bash на Linux/macOS. При первом запуске требуется интернет для NuGet. Расширения VS Code, Visual Studio, Python и отдельный ReportGenerator не нужны.

```bash
dotnet --list-sdks
bash run_tests.sh
bash coverage.sh before
bash coverage.sh after
bash performance.sh
```

Сделай скриншоты каждого результата. Before запускает только первоначальный тест, after — все 21 модульный тестовый случай. Замер производительности запускается отдельно (ещё один тест). Покрытие включает только библиотеку MiniShop. XML и текстовые итоги сохраняются в results/before и results/after. Скрипт after завершается ошибкой, если хотя бы один показатель ниже 100%. Фактические значения нужно подтвердить запуском.

## Рефакторинг
В before-refactoring находится реконструированный исходный проект (не входит в решение). В src/MiniShop используется внедрение IDiscountService через конструктор; алгоритмы сохранены. Сборка исходного варианта: `dotnet build before-refactoring/MiniShop.csproj`.

## GitHub
В Actions проверь workflow MiniShop CI, job test. В Settings → Rules → Rulesets (или Branches → Branch protection) создай правило для main: требовать pull request и успешную проверку test перед слиянием. Для подтверждения сделай скриншоты успешного CI и правила.

## Отчёт
Вставь фактические скриншоты, проценты покрытия, адрес репозитория, группу и форму обучения. Замер Stopwatch в терминале и CI — микрозамер, не отдельное профилирование IDE и не доказательство ускорения.
