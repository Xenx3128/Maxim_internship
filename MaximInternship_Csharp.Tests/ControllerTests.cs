using System;
using System.Threading.Tasks;
using MaximInternship_Csharp.Models;
using MaximInternship_Csharp.Services;
using MaximInternship_Csharp.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace MaximInternship_Csharp.Tests;

[TestFixture]
public class DriverLocateControllerTests
{
    private Mock<IDriverLocateService> _mockService;
    private Mock<ILogger<DriverLocateController>> _mockLogger;  // Logger mock
    private DriverLocateController _controller;

    [SetUp]
    public void SetUp()
    {
        _mockService = new Mock<IDriverLocateService>();
        _mockLogger = new Mock<ILogger<DriverLocateController>>();
        _controller = new DriverLocateController(_mockService.Object, _mockLogger.Object);
    }

    [Test]
    public async Task AddOrUpdateDriver_Success_ReturnsOkWithMessage()
    {
        var request = new DriverData { Id = 1, X = 5, Y = 5 };
        _mockService.Setup(s => s.AddOrUpdateDriverAsync(request))
                    .ReturnsAsync((true, "Координаты успешно добавлены", 200));

        var result = await _controller.AddOrUpdateDriver(request);

        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult.Value, Is.EqualTo("Координаты успешно добавлены"));
    }

    [Test]
    public async Task AddOrUpdateDriver_Failure_ReturnsBadRequest()
    {
        var request = new DriverData { Id = 1, X = 99, Y = 99 };
        _mockService.Setup(s => s.AddOrUpdateDriverAsync(request))
                    .ReturnsAsync((false, "Координаты некорректны", 400));

        var result = await _controller.AddOrUpdateDriver(request);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo("Координаты некорректны"));
    }

    [Test]
    public async Task AssignDriver_Success_ReturnsOkWithResponse()
    {
        var request = new OrderRequest { OrderId = 1, X = 5, Y = 5 };
        var expectedResponse = new DriverAssignmentResponse { DriverId = 1, RouteLength = 5 };
        
        _mockService.Setup(s => s.AssignDriverToOrderAsync(request))
                    .ReturnsAsync((true, expectedResponse, string.Empty));

        var result = await _controller.AssignDriver(request);

        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult.Value, Is.EqualTo(expectedResponse));
    }

    [Test]
    public async Task AssignDriver_Failure_ReturnsBadRequest()
    {
        var request = new OrderRequest { OrderId = 1, X = 5, Y = 5 };
        _mockService.Setup(s => s.AssignDriverToOrderAsync(request))
                    .ReturnsAsync((false, null, "Свободных водителей нет"));

        var result = await _controller.AssignDriver(request);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo("Свободных водителей нет"));
    }

    [Test]
    public async Task FindNearest_InvalidMapSize_ReturnsBadRequest()
    {
        var request = new SearchRequestData { N = 0, M = 10, OrderX = 5, OrderY = 5, Count = 1 };
        var result = await _controller.FindNearest(request);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo("Размеры карты (N, M) должны быть больше 0."));
    }

    [Test]
    public async Task FindNearest_InvalidOrderCoordinates_ReturnsBadRequest()
    {
        var request = new SearchRequestData { N = 10, M = 10, OrderX = 15, OrderY = 5, Count = 1 };
        var result = await _controller.FindNearest(request);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo("Заказ находится за пределами границ карты."));
    }

    [Test]
    public async Task FindNearest_InvalidCount_ReturnsBadRequest()
    {
        var request = new SearchRequestData { N = 10, M = 10, OrderX = 5, OrderY = 5, Count = 0 };
        var result = await _controller.FindNearest(request);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo("Количество искомых водителей должно быть больше 0."));
    }

    [Test]
    public async Task FindNearest_ServiceThrowsException_Returns500()
    {
        var request = new SearchRequestData { N = 10, M = 10, OrderX = 5, OrderY = 5, Count = 1 };
        _mockService.Setup(s => s.FindNearestDriversAsync(request))
                    .ThrowsAsync(new Exception("Database connection failed"));

        var result = await _controller.FindNearest(request);

        var statusCodeResult = result as ObjectResult;
        Assert.That(statusCodeResult, Is.Not.Null);
        Assert.That(statusCodeResult.StatusCode, Is.EqualTo(500));
        Assert.That(statusCodeResult.Value, Does.Contain("Внутренняя ошибка сервера: Database connection failed"));
    }
}