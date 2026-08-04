using System.Threading;
using System.Threading.Tasks;
using MaximInternship_Csharp.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MaximInternship_Csharp.Middleware;

public class ConcurrencyLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly int _limit;
    private int _currentRequests;
    private readonly ILogger<ConcurrencyLimitMiddleware> _logger; // Добавлен логгер

    public ConcurrencyLimitMiddleware(
        RequestDelegate next, 
        IOptions<AppSettings> appSettings,
        ILogger<ConcurrencyLimitMiddleware> logger) // Внедрение через конструктор
    {
        _next = next;
        _limit = appSettings.Value.ParallelLimit;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        int current = Interlocked.Increment(ref _currentRequests);

        if (current > _limit)
        {
            Interlocked.Decrement(ref _currentRequests);
            
            // Логирование случая превышения лимита (Warning, так как это ожидаемое поведение системы при нагрузке)
            _logger.LogWarning("Concurrency limit exceeded ({Limit}). Request to {Path} rejected with 503.", 
                _limit, context.Request.Path);
            
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsync("Service Unavailable: Concurrent request limit exceeded.");
            return;
        }

        try
        {
            await _next(context);
        }
        finally
        {
            Interlocked.Decrement(ref _currentRequests);
        }
    }
}