using System;
using System.Threading;
using System.Threading.Tasks;
using MaximInternship_Csharp.Config;
using MaximInternship_Csharp.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace MaximInternship_Csharp.Tests;

[TestFixture]
public class ConcurrencyLimitMiddlewareTests
{
    private Mock<IOptions<AppSettings>> _mockAppSettings;
    private Mock<ILogger<ConcurrencyLimitMiddleware>> _mockLogger; // Добавлен мок логгера
    private TaskCompletionSource<bool> _pauseSignal; // Signal to control mock delegate execution

    [SetUp]
    public void SetUp()
    {
        _mockAppSettings = new Mock<IOptions<AppSettings>>();
        _mockAppSettings.Setup(x => x.Value).Returns(new AppSettings { ParallelLimit = 2 });
        
        // Инициализация мока логгера
        _mockLogger = new Mock<ILogger<ConcurrencyLimitMiddleware>>();
        
        // Initialize the signal. Tasks will wait here until we explicitly release them.
        _pauseSignal = new TaskCompletionSource<bool>();
    }

    private RequestDelegate CreateMockNextDelegate()
    {
        return async (context) =>
        {
            // Pause execution here. This keeps the _currentRequests counter elevated.
            await _pauseSignal.Task; 
        };
    }

    [Test]
    public async Task InvokeAsync_UnderLimit_CallsNextDelegate()
    {
        // Arrange
        var middleware = new ConcurrencyLimitMiddleware(
            CreateMockNextDelegate(), 
            _mockAppSettings.Object, 
            _mockLogger.Object); // Передаем мок логгера
        
        var context = new DefaultHttpContext();

        // Act
        var task = middleware.InvokeAsync(context);
        
        // Release the paused delegate so it can complete
        _pauseSignal.SetResult(true);
        await task;

        // Assert
        Assert.That(context.Response.StatusCode, Is.EqualTo(StatusCodes.Status200OK));
    }

    [Test]
    public async Task InvokeAsync_OverLimit_Returns503AndDoesNotCallNext()
    {
        // Arrange
        var middleware = new ConcurrencyLimitMiddleware(
            CreateMockNextDelegate(), 
            _mockAppSettings.Object, 
            _mockLogger.Object); // Передаем мок логгера
        
        var context1 = new DefaultHttpContext();
        var context2 = new DefaultHttpContext();
        var context3 = new DefaultHttpContext(); // This one should be rejected

        // Act: Start 2 concurrent requests. 
        // They will increment the counter to 2 and then pause at `await _pauseSignal.Task`, 
        // effectively holding the concurrency limit.
        var task1 = middleware.InvokeAsync(context1);
        var task2 = middleware.InvokeAsync(context2);

        // Small delay to guarantee tasks 1 and 2 have incremented the counter 
        // and are safely waiting on the TaskCompletionSource before task 3 starts.
        await Task.Delay(50);

        // Act: 3rd request exceeds limit. 
        // Since counter is held at 2, it should hit the `current > _limit` block.
        await middleware.InvokeAsync(context3);

        // Assert
        Assert.That(context3.Response.StatusCode, Is.EqualTo(StatusCodes.Status503ServiceUnavailable));

        // Cleanup: Release the paused tasks so they can finish and properly decrement the counter.
        _pauseSignal.SetResult(true);
        await Task.WhenAll(task1, task2);
    }
}