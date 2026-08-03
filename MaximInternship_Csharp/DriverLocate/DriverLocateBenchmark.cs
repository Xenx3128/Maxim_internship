using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using MaximInternship_Csharp.DriverLocate;


namespace MaximInternship_Csharp.DriverLocate.Benchmark;


public class DriverLocateBenchmark
{
    private Graph _graph = null!;
    private Point _orderLocation;
    private const int DriversCount = 50;
    private const int NearestCount = 5;

    [GlobalSetup]
    public void GlobalSetup()
    {
        // Create map (graph)
        int n = 200;
        int m = 200;
        _graph = new Graph(n, m);

        // TODO: use api for random numbers
        var random = new Random(42); 

        // Place random drivers
        var usedPositions = new HashSet<string>();
        int driversAdded = 0;

        while (driversAdded < DriversCount)
        {
            int x = random.Next(0, n);
            int y = random.Next(0, m);
            string posKey = $"{x},{y}";

            if (!usedPositions.Contains(posKey))
            {
                _graph.AddDriver(x, y, driverId: driversAdded + 1);
                usedPositions.Add(posKey);
                driversAdded++;
            }
        }

        // Order at the centre of the map
        _orderLocation = new Point(n / 2, m / 2);
    }

    // Testing BFS
    [Benchmark(Description = "BFS")]
    public List<(int driverId, int distance)> BenchmarkBFS()
    {
        return _graph.FindNearestBFS(_orderLocation, NearestCount);
    }

    // Testing Dijkstra
    [Benchmark(Description = "Dijkstra")]
    public List<(int driverId, int distance)> BenchmarkDijkstra()
    {
        return _graph.FindNearestDijkstra(_orderLocation, NearestCount);
    }

    // Testing A*
    [Benchmark(Description = "A-star")]
    public List<(int driverId, int distance)> BenchmarkAStar()
    {
        return _graph.FindNearestAStar(_orderLocation, NearestCount);
    }
}
