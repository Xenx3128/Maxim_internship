namespace MaximInternship_Csharp.Models;

public class DriverResultData
{
    public int DriverId { get; set; }
    public int Distance { get; set; }
}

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