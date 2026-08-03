using System.Diagnostics;
using MaximInternship_Csharp.Models;
using MaximInternship_Csharp.DriverLocate;

namespace MaximInternship_Csharp.Services;


public interface IDriverLocateService
{
    FullSearchResponseData FindNearestDrivers(SearchRequestData request);
}

public class DriverLocateService : IDriverLocateService
{
    public FullSearchResponseData FindNearestDrivers(SearchRequestData request)
    {
        var startPoint = new Point(request.OrderX, request.OrderY);
        var response = new FullSearchResponseData();

        // TODO: divide map creation and search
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

        return response;
    }
}