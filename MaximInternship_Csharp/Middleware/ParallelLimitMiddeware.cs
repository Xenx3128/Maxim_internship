using MaximInternship_Csharp.Config;
using Microsoft.Extensions.Options;

namespace MaximInternship_Csharp.Middleware;

public class ConcurrencyLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly int _limit;
    private int _currentRequests; // Atomic counter

    public ConcurrencyLimitMiddleware(RequestDelegate next, IOptions<AppSettings> appSettings)
    {
        _next = next;
        _limit = appSettings.Value.ParallelLimit;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Atomic increment
        int current = Interlocked.Increment(ref _currentRequests);

        if (current > _limit)
        {
            // Limit is reached: atomic decrement and raise exception 503
            Interlocked.Decrement(ref _currentRequests);
            
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsync("Service Unavailable: Concurrent request limit exceeded.");
            return;
        }

        try
        {
            // Processing request
            await _next(context);
        }
        finally
        {
            // Atomic decrease after request is finished
            Interlocked.Decrement(ref _currentRequests);
        }
    }
}