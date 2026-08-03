# Maxim technology internship task

## Задание

Реализовать механизм подбора водителя на заказ. Карта представляет собой прямоугольную сетку N×M (квадраты 1×1), где в каждой ячейке может находиться только один водитель. Координаты водителя или заказа задаются парой X (0 ≤ X < N) и Y (0 ≤ Y < M). Каждый водитель имеет уникальный идентификатор.

Требования:
- Реализовать **3 и более разных алгоритма** поиска **5 ближайших** к заказу водителей.
- Сравнить производительность алгоритмов с помощью библиотеки **BenchmarkDotNet**.
- Скриншот(-ы) результатов сравнения добавить в **Readme.md** в Git.
- Покрыть все алгоритмы тестами с использованием **NUnit**.

## Особенности реализации

### Структура проекта

- `MaximInternship_Csharp/DriverLocate/DriverLocate.cs` — граф сетки и реализация трёх алгоритмов поиска:
  - **BFS** (`FindNearestBFS`) — обход в ширину по 4-соседям.
  - **Dijkstra** (`FindNearestDijkstra`) — на базе `PriorityQueue` (кратчайшие пути до водителей).
  - **A\*** (`FindNearestAStar`) — эвристический поиск с манхэттенской эвристикой (`Heuristic`).
- `MaximInternship_Csharp/DriverLocate/DriverLocateBenchmark.cs` — бенчмарки трёх алгоритмов (BenchmarkDotNet).
- `MaximInternship_Csharp/Services/DriverLocateService.cs` — сервис выбора алгоритма и формирования ответа.
- `MaximInternship_Csharp/Controllers/DriverLocateController.cs` — REST API `POST /api/DriverLocate/find-nearest` с валидацией входных данных.
- `MaximInternship_Csharp.Tests/GraphSearchTests.cs` — NUnit-тесты для всех трёх алгоритмов.

### Ключевые решения

- Карта строится как **граф** с рёбрами между 4 соседями каждой клетки.
- Водители хранятся в `Dictionary<Point, int>` (координата → уникальный ID), что гарантирует только одного водителя на клетку.
- Результаты каждого алгоритма — список пар `(driverId, distance)` ближайших водителей.
- Можно запускать любой из алгоритмов или все сразу (параметр `Algorithm`: `BFS`, `Dijkstra`, `AStar`, `All`).
- Бенчмарк запускается флагом `--benchmark`, тесты — в стандартном тестовом проекте NUnit.

## Результаты сравнения (BenchmarkDotNet)

Замеры для карты **200×200** с **50 случайными водителями**, поиск **5 ближайших**; порядок заказа — центр карты.

Среда: `.NET 10.0.6`, `AMD Ryzen 7 7800X3D`, Windows 11.

| Method   | Mean     | Error   | StdDev  |
|--------- |---------:|--------:|--------:|
| BFS      | 202.7 μs | 3.81 μs | 3.38 μs |
| Dijkstra | 323.9 μs | 5.37 μs | 5.51 μs |
| A-star   | 176.1 μs | 3.52 μs | 5.15 μs |

**Вывод:** алгоритм **A\*** показал наилучшую производительность (176.1 μs), **BFS** — чуть медленнее (202.7 μs), **Dijkstra** — самый медленный (323.9 μs).

Скриншот отчёта BenchmarkDotNet: [docs/screenshots/benchmark-report.html](docs/screenshots/benchmark-report.html)

## Запуск

```bash
# Запуск бенчмарков (BenchmarkDotNet)
dotnet run --project MaximInternship_Csharp -- --benchmark

# Запуск тестов (NUnit)
dotnet test MaximInternship_Csharp.Tests