using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using MaximInternship_Csharp.Config;
using MaximInternship_Csharp.DriverLocate;
using MaximInternship_Csharp.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MaximInternship_Csharp.Services;

public interface IDriverLocateService
{
    Task<(bool Success, string Message, int StatusCode)> AddOrUpdateDriverAsync(DriverData request);
    Task<(bool Success, DriverAssignmentResponse? Response, string ErrorMessage)> AssignDriverToOrderAsync(OrderRequest request);
    Task<FullSearchResponseData> FindNearestDriversAsync(SearchRequestData request);
}

public class DriverLocateService : IDriverLocateService
{
    private readonly Graph _graph;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly int _mapN;
    private readonly int _mapM;
    private readonly int _driversToSearchCount;
    private readonly ILogger<DriverLocateService> _logger;

    // Initialize map and settings
    public DriverLocateService(
        IOptions<MapSettings> mapSettings, 
        IOptions<AppSettings> appSettings,
        IHttpClientFactory httpClientFactory, 
        ILogger<DriverLocateService> logger)
    {
        _mapN = mapSettings.Value.N;
        _mapM = mapSettings.Value.M;
        // Incorrect driver count protection
        _driversToSearchCount = appSettings.Value.DriversToSearchCount > 0 
            ? appSettings.Value.DriversToSearchCount 
            : 5;
            
        _graph = new Graph(_mapN, _mapM);
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<FullSearchResponseData> FindNearestDriversAsync(SearchRequestData request)
    {
        var startPoint = new Point(request.OrderX, request.OrderY);
        var response = new FullSearchResponseData();

        // For benchmarking purposes, we create a temporary graph.
        var map = new Graph(request.N, request.M);

        foreach (var driver in request.Drivers)
        {
            map.AddDriver(driver.X, driver.Y, driver.Id);
        }
        
        List<string> algorithmsToRun;

        switch (request.Algorithm.ToLower())
        {
            case "all":
                algorithmsToRun = new List<string> { "BFS", "Dijkstra", "AStar" };
                break;
            case "bfs":
                algorithmsToRun = new List<string> { "BFS"};
                break;
            case "dijkstra":
                algorithmsToRun = new List<string> { "Dijkstra"};
                break;
            case "astar":
                algorithmsToRun = new List<string> { "AStar"};
                break;
            default:
                algorithmsToRun = new List<string> { "AStar"}; // Default algorithm
                break;
        }

        foreach (var algo in algorithmsToRun)
        {
            var algoResult = new SearchResponseData { AlgorithmName = algo };
            var stopwatch = Stopwatch.StartNew();

            List<(int driverId, int distance)> results;

            switch (algo)
            {
                case "BFS":
                    results = map.FindNearestBFS(startPoint, request.Count);
                    break;
                case "Dijkstra":
                    results = map.FindNearestDijkstra(startPoint, request.Count);
                    break;
                case "AStar":
                    results = map.FindNearestAStar(startPoint, request.Count);
                    break;
                default:
                    results = new List<(int, int)>(); // Empty list
                    break;
            }
            stopwatch.Stop();

            algoResult.ExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds;

            algoResult.Results = results.Select(r => new DriverResultData 
            { 
                DriverId = r.driverId, 
                Distance = r.distance 
            }).ToList();

            response.AllResults.Add(algoResult);
        }

        return await Task.FromResult(response);
    }

    public async Task<(bool Success, string Message, int StatusCode)> AddOrUpdateDriverAsync(DriverData request)
    {
        // Check if driver is moving to a new location to log it properly
        var currentLocation = _graph.GetDriverLocation(request.Id);
        bool isMoving = currentLocation.HasValue && (currentLocation.Value.X != request.X || currentLocation.Value.Y != request.Y);

        // Validate map boundaries for the new coordinates
        bool isValidBounds = request.X >= 0 && request.X < _mapN && request.Y >= 0 && request.Y < _mapM;

        if (!isValidBounds)
        {
            // If moving to invalid bounds, remove the driver from their previous location as per requirements
            if (isMoving)
            {
                _graph.RemoveDriver(request.Id, out _);
                _logger.LogInformation("Водитель {DriverId} удален с карты, так как переместился за её пределы (X={X}, Y={Y})", 
                    request.Id, request.X, request.Y);
            }

            _logger.LogWarning("Водитель {DriverId} попытался переместиться на некорректные координаты: X={X}, Y={Y}. Границы карты: 0 <= X < {N}, 0 <= Y < {M}", 
                request.Id, request.X, request.Y, _mapN, _mapM);
                
            return (false, "Координаты некорректны", 400);
        }

        // NOTE: The check for occupied cells has been REMOVED to fulfill the optional requirement:
        // "Possibility of placing two or more drivers at the same coordinates (within a 1x1 square)".

        // Remove driver from old location if they are moving to a valid location
        if (isMoving)
        {
            _graph.RemoveDriver(request.Id, out _);
        }

        // Add driver to the new location (multiple drivers per cell are now allowed)
        _graph.AddDriver(request.X, request.Y, request.Id);

        string message = isMoving ? "Координаты успешно изменены" : "Координаты успешно добавлены";
        
        if (isMoving)
        {
            _logger.LogInformation("Водитель {DriverId} перемещен с ({OldX}, {OldY}) на ({NewX}, {NewY})", 
                request.Id, currentLocation.Value.X, currentLocation.Value.Y, request.X, request.Y);
        }
        else
        {
            _logger.LogInformation("Водитель {DriverId} успешно добавлен/обновлен на координатах ({X}, {Y})", 
                request.Id, request.X, request.Y);
        }

        return (true, message, 200);
    }
    
    // Returns random driver id via API or .NET Random if API fails
    private async Task<int> GetRandomIndexAsync(int maxExclusive)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            // Request external API for a random number
            var response = await client.GetStringAsync($"https://www.randomnumberapi.com/api/v1.0/random?min=0&max={maxExclusive - 1}&amount=1");
            var numbers = JsonSerializer.Deserialize<int[]>(response);
            
            if (numbers != null && numbers.Length > 0)
            {
                return numbers[0];
            }
        }
        catch (Exception ex)
        {
            // Log warning when external API fails, indicating fallback is being used
            _logger.LogWarning(ex, "Сбой внешнего API случайных чисел. Используется встроенный генератор .NET Random.Shared (maxExclusive: {Max})", maxExclusive);
        }

        return Random.Shared.Next(0, maxExclusive);
    }

    // Find closest drivers to order, choose a random found one and return the path to it
    public async Task<(bool Success, DriverAssignmentResponse? Response, string ErrorMessage)> AssignDriverToOrderAsync(OrderRequest request)
    {
        // Validate order boundaries
        if (request.X < 0 || request.X >= _mapN || request.Y < 0 || request.Y >= _mapM)
        {
            _logger.LogWarning("Заказ {OrderId} создан с некорректными координатами: X={X}, Y={Y}. Границы карты: 0 <= X < {N}, 0 <= Y < {M}", 
                request.OrderId, request.X, request.Y, _mapN, _mapM);
            return (false, null, "Координаты некорректны");
        }

        // Check if there are any drivers on the map
        if (_graph.GetDriversCount() == 0)
        {
            _logger.LogWarning("Заказ {OrderId} не может быть выполнен: на карте нет доступных водителей", request.OrderId);
            return (false, null, "Свободных водителей нет");
        }

        var startPoint = new Point(request.X, request.Y);

        // Find nearest drivers using the best algorithm (A*) and the configured count
        var nearestDrivers = _graph.FindNearestAStar(startPoint, _driversToSearchCount);

        if (nearestDrivers.Count == 0)
        {
            _logger.LogWarning("Заказ {OrderId} не может быть выполнен: водители не найдены в пределах досягаемости", request.OrderId);
            return (false, null, "Свободных водителей нет");
        }

        // Get random index from external API or fallback
        int randomIndex = await GetRandomIndexAsync(nearestDrivers.Count);
        var chosenDriver = nearestDrivers[randomIndex];

        // Get chosen driver's current location
        var driverLocation = _graph.GetDriverLocation(chosenDriver.driverId);
        if (driverLocation == null)
        {
            _logger.LogError("Критическая ошибка: выбранный водитель {DriverId} для заказа {OrderId} не найден в реестре графа", chosenDriver.driverId, request.OrderId);
            return (false, null, "Свободных водителей нет");
        }

        // Reconstruct the shortest path from driver to order
        var routePoints = _graph.GetShortestPath(driverLocation.Value, startPoint);

        var response = new DriverAssignmentResponse
        {
            DriverId = chosenDriver.driverId,
            DriverLocation = new RoutePoint { X = driverLocation.Value.X, Y = driverLocation.Value.Y },
            RouteLength = chosenDriver.distance,
            Route = routePoints.Select(p => new RoutePoint { X = p.X, Y = p.Y }).ToList()
        };

        _logger.LogInformation("Заказ {OrderId} успешно назначен водителю {DriverId} на расстоянии {Distance}", 
            request.OrderId, chosenDriver.driverId, chosenDriver.distance);

        return (true, response, string.Empty);
    }
}