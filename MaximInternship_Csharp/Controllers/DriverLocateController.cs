using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MaximInternship_Csharp.Models;
using MaximInternship_Csharp.Services;

namespace MaximInternship_Csharp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriverLocateController : ControllerBase
{
    private readonly IDriverLocateService _locateService;
    private readonly ILogger<DriverLocateController> _logger;

    public DriverLocateController(IDriverLocateService locateService, ILogger<DriverLocateController> logger)
    {
        _locateService = locateService;
        _logger = logger;
    }

    // Adds or updates driver coordinates.
    [HttpPost("driver")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddOrUpdateDriver([FromBody] DriverData request)
    {
        // Delegate validation and business logic to the service
        var result = await _locateService.AddOrUpdateDriverAsync(request);

        if (!result.Success)
        {
            // Log warning for expected business rule violations (bad input)
            _logger.LogWarning("Не удалось добавить/обновить водителя {DriverId}: {Message}. Координаты: X={X}, Y={Y}", 
                request.Id, result.Message, request.X, request.Y);
            
            return BadRequest(result.Message);
        }

        _logger.LogInformation("Водитель {DriverId} успешно добавлен/обновлен на координатах X={X}, Y={Y}", 
            request.Id, request.X, request.Y);

        return Ok(result.Message);
    }

    // Assigns the best available driver to an order.
    [HttpPost("order")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AssignDriver([FromBody] OrderRequest request)
    {
        // Delegate validation and business logic to the service
        var result = await _locateService.AssignDriverToOrderAsync(request);

        if (!result.Success)
        {
            // Log warning for order assignment failures
            _logger.LogWarning("Не удалось назначить водителя для заказа {OrderId}: {ErrorMessage}. Координаты: X={X}, Y={Y}", 
                request.OrderId, result.ErrorMessage, request.X, request.Y);
            
            return BadRequest(result.ErrorMessage);
        }

        _logger.LogInformation("Водитель {DriverId} успешно назначен на заказ {OrderId}", 
            result.Response.DriverId, request.OrderId);

        return Ok(result.Response);
    }

    // Find nearest drivers to an order location using path searching algorithms.
    [HttpPost("find-nearest")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> FindNearest([FromBody] SearchRequestData request)
    {
        // Basic input validation
        if (request.N <= 0 || request.M <= 0)
        {
            _logger.LogWarning("Некорректные размеры карты в запросе FindNearest: N={N}, M={M}", request.N, request.M);
            return BadRequest("Размеры карты (N, M) должны быть больше 0.");
        }
        if (request.OrderX < 0 || request.OrderX >= request.N || 
            request.OrderY < 0 || request.OrderY >= request.M)
        {
            _logger.LogWarning("Координаты заказа выходят за границы карты в запросе FindNearest: X={X}, Y={Y}, N={N}, M={M}", 
                request.OrderX, request.OrderY, request.N, request.M);
            return BadRequest("Заказ находится за пределами границ карты.");
        }
        if (request.Count <= 0)
        {
            _logger.LogWarning("Некорректное количество водителей в запросе FindNearest: Count={Count}", request.Count);
            return BadRequest("Количество искомых водителей должно быть больше 0.");
        }

        // Run search algorithms
        try
        {
            // Updated to async call to match the service interface
            var result = await _locateService.FindNearestDriversAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Log error for unexpected exceptions, including the stack trace
            _logger.LogError(ex, "Внутренняя ошибка сервера при обработке запроса FindNearest для OrderX={X}, OrderY={Y}", 
                request.OrderX, request.OrderY);
            
            return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
        }
    }
}