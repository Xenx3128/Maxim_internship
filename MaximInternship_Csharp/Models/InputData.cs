namespace MaximInternship_Csharp.Models;


public class DriverData
{
    public int Id { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
}


// Model for driver search data input
public class SearchRequestData
{
    public int N { get; set; } // Map width
    public int M { get; set; } // Map height
    public List<DriverData> Drivers { get; set; } = new();
    public int OrderX { get; set; } // Order positiohn X 
    public int OrderY { get; set; } // Order positiohn Y
    public int Count { get; set; } = 5; // No of drivers to search

    // Algorithm name
    // "BFS", "Dijkstra", "AStar" or "All"
    public string Algorithm { get; set; } = "AStar"; 
}


public class OrderRequest
{
    public int OrderId { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
}