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
    private readonly ILogger<ConcurrencyLimitMiddleware> _logger;

    public ConcurrencyLimitMiddleware(
        RequestDelegate next, 
        IOptions<AppSettings> appSettings,
        ILogger<ConcurrencyLimitMiddleware> logger)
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
            
            _logger.LogWarning("Превышение лимита запросов ({Limit}), при запросе к {Path} вызвано исключение 503.", 
                _limit, context.Request.Path);
            
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsync("Сервис недоступен: Превышение лимита запросов.");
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