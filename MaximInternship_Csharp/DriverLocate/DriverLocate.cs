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
    private Dictionary<Point, int> _drivers;
    public int N { get; } // Grid width
    public int M { get; } // Grid height

    public Dictionary<Point, List<Point>> NeighborList => _neighborList;

    public Graph(int n, int m)
    {
        N = n;
        M = m;
        _neighborList = new Dictionary<Point, List<Point>>();
        _drivers = new Dictionary<Point, int>();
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
            _drivers[p] = driverId;
        }
        //!!! Add exception
    }

    private bool HasDriver(Point p, out int driverId)
    {
        return _drivers.TryGetValue(p, out driverId);

        //!!! Add exception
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

            if (HasDriver(current, out int driverId))
            {
                result.Add((driverId, dist));
                if (result.Count == count) break; // Fount required amount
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

            if (HasDriver(current, out int driverId))
            {

                if (!result.Any(r => r.driverId == driverId)) 
                {
                    result.Add((driverId, currentDist));
                    if (result.Count == count)
                    {
                        break;
                    } 
                }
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
        
        // PriorityQueue: вершина, приоритет (f = g + h)
        var pq = new PriorityQueue<Point, int>();
        
        int startH = Heuristic(start, driverPoints);
        pq.Enqueue(start, startH);

        while (pq.Count > 0 && result.Count < count)
        {
            var current = pq.Dequeue();
            int currentG = gScores[current];

            // If driver exists in current point
            if (HasDriver(current, out int driverId))
            {
                // Check for duplicates1
                if (!result.Any(r => r.driverId == driverId))
                {
                    result.Add((driverId, currentG));
                    if (result.Count == count)
                    {
                        break; // All drivers found
                    } 
                }
            }

            foreach (var neighbor in _neighborList[current])
            {
                int tentativeG = currentG + 1; // Change to weighted graph later

                // Edge relaxation
                if (!gScores.TryGetValue(neighbor, out int oldG) || tentativeG < oldG)
                {
                    gScores[neighbor] = tentativeG;
                    int h = Heuristic(neighbor, driverPoints);
                    int f = tentativeG + h;
                    pq.Enqueue(neighbor, f);
                }
            }
        }

        return result;
    }

    // Heuristic using Manhattan function
    private int Heuristic(Point current, List<Point> targets)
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

}
