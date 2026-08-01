namespace DriverLocate;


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
    public int N { get; } // Width
    public int M { get; } // Height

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
        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                Point current = new Point(x, y);
                _neighborList[current] = new List<Point>();

                for (int i = 0; i < 4; i++)
                {
                    int nx = x + dx[i];
                    int ny = y + dy[i];
                    
                    if (nx >= 0 && nx < N && ny >= 0 && ny < M)
                    {
                        _neighborList[current].Add(new Point(nx, ny));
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
                    if (result.Count == count) break;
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

}
