using Microsoft.AspNetCore.Mvc;
using MaximInternship_Csharp.Controllers;
using MaximInternship_Csharp.Models;
using MaximInternship_Csharp.Services;
using Moq;

namespace MaximInternship_Csharp.Tests;


[TestFixture]
public class DriverLocateControllerTests
{
    private Mock<IDriverLocateService> _mockService;
    private DriverLocateController _controller;

    [SetUp]
    public void SetUp()
    {
        _mockService = new Mock<IDriverLocateService>();
        _controller = new DriverLocateController(_mockService.Object);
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
}
