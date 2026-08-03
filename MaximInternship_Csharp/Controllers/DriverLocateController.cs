using Microsoft.AspNetCore.Mvc;
using MaximInternship_Csharp.Models;
using MaximInternship_Csharp.Services;

namespace MaximInternship_Csharp.Controllers;


[ApiController]
[Route("api/[controller]")]
public class DriverLocateController : ControllerBase
{
    private readonly IDriverLocateService _locateService;

    public DriverLocateController(IDriverLocateService locateService)
    {
        _locateService = locateService;
    }

    // Find nearest drivers to an order location using path searching algorithms
    [HttpPost("find-nearest")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult FindNearest([FromBody] SearchRequestData request)
    {
        // Basic input validation
        if (request.N <= 0 || request.M <= 0)
        {
            return BadRequest("Map sizes (N, M) should be bigger than 0.");
        }
        if (request.OrderX < 0 || request.OrderX >= request.N || 
            request.OrderY < 0 || request.OrderY >= request.M)
        {
            return BadRequest("Order is outside the map boundaries.");
        }
        if (request.Count <= 0)
        {
            return BadRequest("Number of drivers to search for should be bigger than 0.");
        }

        // Run search algorithms
        try
        {
            var result = _locateService.FindNearestDrivers(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}