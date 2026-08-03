# Maxim technology internship task

## Особенности реализации

### Ключевые решения

- Карта строится как **граф** с рёбрами между 4 соседями каждой клетки.
- Водители хранятся в `Dictionary<Point, int>` (координата → уникальный ID), что гарантирует только одного водителя на клетку.
- Результаты каждого алгоритма — список пар `(driverId, distance)` ближайших водителей.
- Можно запускать любой из алгоритмов или все сразу (параметр `Algorithm`: `BFS`, `Dijkstra`, `AStar`, `All`).
- Бенчмарк запускается флагом `--benchmark`, тесты — в стандартном тестовом проекте NUnit.
- Задание выполнялось как проект ASP.NET Core Web API, полноценная проработка эндпоинтов будет реализована во 2 части задания.

### Структура проекта

- `MaximInternship_Csharp/DriverLocate/DriverLocate.cs` — граф сетки и реализация трёх алгоритмов поиска:
  - **BFS** (`FindNearestBFS`) — обход в ширину по 4-соседям.
  - **Dijkstra** (`FindNearestDijkstra`) — на базе `PriorityQueue` (кратчайшие пути до водителей).
  - **A\*** (`FindNearestAStar`) — эвристический поиск с манхэттенской эвристикой (`Heuristic`).
- `MaximInternship_Csharp/DriverLocate/DriverLocateBenchmark.cs` — бенчмарки трёх алгоритмов (BenchmarkDotNet).
- `MaximInternship_Csharp/Services/DriverLocateService.cs` — сервис выбора алгоритма и формирования ответа.
- `MaximInternship_Csharp/Controllers/DriverLocateController.cs` — REST API `POST /api/DriverLocate/find-nearest` с валидацией входных данных.
- `MaximInternship_Csharp.Tests/GraphSearchTests.cs` — NUnit-тесты для всех трёх алгоритмов.

## Результаты сравнения Benchmark

Замеры для карты **200×200** с **50 случайными водителями**, поиск **5 ближайших**; порядок заказа — центр карты.

**Скриншот отчёта:**  
![Alt text](docs/screenshots/Benchmark_Screenshot.png)  
**Вывод:** алгоритм **A\*** показал наилучшую производительность (176.1 μs), **BFS** — чуть медленнее (202.7 μs), **Dijkstra** — самый медленный (323.9 μs).
