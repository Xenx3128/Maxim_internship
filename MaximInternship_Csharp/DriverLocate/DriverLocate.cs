using System;
using System.Collections.Generic;
using System.Linq;

namespace MaximInternship_Csharp.DriverLocate;

public struct Point : IEquatable<Point>
{
    public int X { get; set; }
    public int Y { get; set; }
    
    public int Driver { get; set; } 

    public Point(int x, int y, int driver = 0)
    {
        X = x;
        Y = y;
        Driver = driver;
    }

    public bool Equals(Point other)
    {
        return X == other.X && Y == other.Y;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }
    
    public override string ToString() => $"({X}, {Y})";
}

public class Graph
{
    private Dictionary<Point, List<Point>> _neighborList;
    // Changed to store a list of driver IDs per point to allow multiple drivers in one cell
    private Dictionary<Point, List<int>> _drivers;
    public int N { get; } // Grid width
    public int M { get; } // Grid height

    public Dictionary<Point, List<Point>> NeighborList => _neighborList;

    public Graph(int n, int m)
    {
        N = n;
        M = m;
        _neighborList = new Dictionary<Point, List<Point>>();
        _drivers = new Dictionary<Point, List<int>>();
        BuildGrid();
    }

    private void BuildGrid()
    {
        // Direction pairs to check Up, Down, Left and Right
        int[] directionX = { -1, 1, 0, 0 };
        int[] directionY = { 0, 0, -1, 1 };

        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                Point current = new Point(x, y);
                _neighborList[current] = new List<Point>();

                for (int i = 0; i < 4; i++)
                {
                    // Coordinates of neighboring Points
                    int neighborX = x + directionX[i];
                    int neighborY = y + directionY[i];
                    
                    // If coordinates exist on a grid, add them
                    if (neighborX >= 0 && neighborX < N && neighborY >= 0 && neighborY < M)
                    {
                        _neighborList[current].Add(new Point(neighborX, neighborY));
                    }
                }
            }
        }
    }

    public void AddEdge(Point from, Point to)
    {
        if (!_neighborList.ContainsKey(from))
        {
            _neighborList[from] = new List<Point>();
        }
            
        if (!_neighborList[from].Contains(to))
        {
            _neighborList[from].Add(to);
        }
    }

    public void AddDriver(int x, int y, int driverId)
    {
        Point p = new Point(x, y);
        if (_neighborList.ContainsKey(p))
        {
            if (!_drivers.ContainsKey(p))
            {
                _drivers[p] = new List<int>();
            }
            
            // Add driver only if not already present at this location
            if (!_drivers[p].Contains(driverId))
            {
                _drivers[p].Add(driverId);
            }
        }
    }

    // Returns true and the list of drivers if the point has any drivers
    private bool HasDrivers(Point p, out List<int> driverIds)
    {
        return _drivers.TryGetValue(p, out driverIds);
    }

    // BFS Algorithm
    public List<(int driverId, int distance)> FindNearestBFS(Point start, int count = 5)
    {
        var result = new List<(int driverId, int distance)>();
        var visited = new HashSet<Point>();
        var queue = new Queue<(Point point, int distance)>();

        queue.Enqueue((start, 0));
        visited.Add(start);

        while (queue.Count > 0 && result.Count < count)
        {
            var (current, dist) = queue.Dequeue();

            if (HasDrivers(current, out var driverIds))
            {
                foreach (var driverId in driverIds)
                {
                    if (!result.Any(r => r.driverId == driverId))
                    {
                        result.Add((driverId, dist));
                        if (result.Count == count) break; 
                    }
                }
                // Break outer loop if we already found enough drivers
                if (result.Count == count) break; 
            }

            foreach (var neighbor in _neighborList[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue((neighbor, dist + 1));
                }
            }
        }

        return result;
    }

    /// Dijkstra Algorithm
    public List<(int driverId, int distance)> FindNearestDijkstra(Point start, int count = 5)
    {
        var result = new List<(int driverId, int distance)>();
        var distances = new Dictionary<Point, int> { { start, 0 } };
        
        var pq = new PriorityQueue<Point, int>(); 
        pq.Enqueue(start, 0);

        while (pq.Count > 0 && result.Count < count)
        {
            var current = pq.Dequeue();
            int currentDist = distances[current];

            if (HasDrivers(current, out var driverIds))
            {
                foreach (var driverId in driverIds)
                {
                    if (!result.Any(r => r.driverId == driverId)) 
                    {
                        result.Add((driverId, currentDist));
                        if (result.Count == count) break;
                    } 
                }
                if (result.Count == count) break;
            }

            foreach (var neighbor in _neighborList[current])
            {
                int newDist = currentDist + 1;  // Change to weighted graph later
                
                if (!distances.TryGetValue(neighbor, out int oldDist) || newDist < oldDist)
                {
                    distances[neighbor] = newDist;
                    pq.Enqueue(neighbor, newDist);
                }
            }
        }

        return result;
    }

    // A* Algorithm
    public List<(int driverId, int distance)> FindNearestAStar(Point start, int count = 5)
    {
        var result = new List<(int driverId, int distance)>();
        
        // Collect drivers data
        var driverPoints = _drivers.Keys.ToList();
        if (driverPoints.Count == 0)
        {
            return result;
        } 

        var gScores = new Dictionary<Point, int> { { start, 0 } };
        
        // PriorityQueue: vertex, priority (f = g + h)
        var pq = new PriorityQueue<Point, int>();
        
        int startH = HeuristicMultipleTargets(start, driverPoints);
        pq.Enqueue(start, startH);

        while (pq.Count > 0 && result.Count < count)
        {
            var current = pq.Dequeue();
            int currentG = gScores[current];

            // If drivers exist in current point
            if (HasDrivers(current, out var driverIds))
            {
                foreach (var driverId in driverIds)
                {
                    // Check for duplicates
                    if (!result.Any(r => r.driverId == driverId))
                    {
                        result.Add((driverId, currentG));
                        if (result.Count == count) break; 
                    }
                }
                // Break outer loop if we already found enough drivers
                if (result.Count == count) break; 
            }

            foreach (var neighbor in _neighborList[current])
            {
                int tentativeG = currentG + 1; // Change to weighted graph later

                // Edge relaxation
                if (!gScores.TryGetValue(neighbor, out int oldG) || tentativeG < oldG)
                {
                    gScores[neighbor] = tentativeG;
                    int h = HeuristicMultipleTargets(neighbor, driverPoints);
                    int f = tentativeG + h;
                    pq.Enqueue(neighbor, f);
                }
            }
        }

        return result;
    }

    // Heuristic using Manhattan function for multiple targets
    private int HeuristicMultipleTargets(Point current, List<Point> targets)
    {
        int minDist = int.MaxValue;
        foreach (var target in targets)
        {
            int dist = Math.Abs(current.X - target.X) + Math.Abs(current.Y - target.Y);
            if (dist < minDist)
            {
                minDist = dist;
            } 
        }
        return minDist;
    }

    // Heuristic using Manhattan function for a single target
    private int HeuristicOneTarget(Point current, Point target)
    {
        return Math.Abs(current.X - target.X) + Math.Abs(current.Y - target.Y);
    }

    // Returns if a point in a map is occupied and provides the list of driver IDs
    public bool IsOccupied(int x, int y, out List<int> driverIds)
    {
        return _drivers.TryGetValue(new Point(x, y), out driverIds);
    }

    // Removes a specific driver from a Point
    public bool RemoveDriver(int driverId, out Point oldLocation)
    {
        foreach (var kvp in _drivers)
        {
            if (kvp.Value.Contains(driverId))
            {
                oldLocation = kvp.Key;
                kvp.Value.Remove(driverId);
                
                // If no drivers left at this point, remove the point from the dictionary
                if (kvp.Value.Count == 0)
                {
                    _drivers.Remove(kvp.Key);
                }
                return true;
            }
        }
        oldLocation = new Point(-1, -1);
        return false;
    }

    // Returns the total number of drivers on the map
    public int GetDriversCount()
    {
        return _drivers.Values.Sum(list => list.Count);
    }

    // Find driver location by id
    public Point? GetDriverLocation(int driverId)
    {
        foreach (var kvp in _drivers)
        {
            if (kvp.Value.Contains(driverId)) 
            {
                return kvp.Key;
            }
        }
        return null;
    }

    // Builds the shortest path between two points using A* algorithm.
    // Is called only once, after the driver is already found
    public List<Point> GetShortestPath(Point start, Point target)
    {
        var route = new List<Point>();
        if (!_neighborList.ContainsKey(start) || !_neighborList.ContainsKey(target))
            return route;

        // PriorityQueue to store points to explore
        var openSet = new PriorityQueue<Point, int>();

        // Dictionary to reconstruct the path
        var cameFrom = new Dictionary<Point, Point>();

        // Dictionary to store the exact cost (distance)
        var gScore = new Dictionary<Point, int> { { start, 0 } };

        // Add the start point to the queue with its initial heuristic value as priority
        openSet.Enqueue(start, HeuristicOneTarget(start, target));

        // Continue exploring until the queue is empty
        while (openSet.Count > 0)
        {
            var current = openSet.Dequeue();

            if (current.Equals(target))
            {
                // Reconstruct path
                var path = new List<Point> { current };
                while (cameFrom.ContainsKey(current))
                {
                    current = cameFrom[current];
                    path.Add(current);
                }
                path.Reverse();
                return path;
            }

            // Explore all valid neighbors of the current point
            foreach (var neighbor in _neighborList[current])
            {
                // Calculate g-score
                int tentativeG = gScore[current] + 1;

                // Edge relaxation
                if (!gScore.TryGetValue(neighbor, out int oldG) || tentativeG < oldG)
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    openSet.Enqueue(neighbor, tentativeG + HeuristicOneTarget(neighbor, target));
                }
            }
        }

        return route; // Return empty if no path found
    }
}