namespace MaximInternship_Csharp.Models;

public class DriverResultData
{
    public int DriverId { get; set; }
    public int Distance { get; set; }
}


// Driver search endpoint response model
public class SearchResponseData
{
    public string AlgorithmName { get; set; } = string.Empty;
    public List<DriverResultData> Results { get; set; } = new();
    public double ExecutionTimeMs { get; set; }
}

public class FullSearchResponseData
{
    public List<SearchResponseData> AllResults { get; set; } = new();
}

public class RoutePoint
{
    public int X { get; set; }
    public int Y { get; set; }
}


// Driver assignment endpoint response model
public class DriverAssignmentResponse
{
    public int DriverId { get; set; }
    public RoutePoint DriverLocation { get; set; } = new();
    public int RouteLength { get; set; }
    public List<RoutePoint> Route { get; set; } = new();
}