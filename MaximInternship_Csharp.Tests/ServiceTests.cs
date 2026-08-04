using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MaximInternship_Csharp.Config;
using MaximInternship_Csharp.Models;
using MaximInternship_Csharp.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using NUnit.Framework;

namespace MaximInternship_Csharp.Tests;

[TestFixture]
public class DriverLocateServiceTests
{
    private Mock<IOptions<MapSettings>> _mockMapSettings;
    private Mock<IHttpClientFactory> _mockHttpClientFactory;
    private Mock<ILogger<DriverLocateService>> _mockLogger;  // Logger mock
    private DriverLocateService _service;

    [SetUp]
    public void SetUp()
    {
        _mockMapSettings = new Mock<IOptions<MapSettings>>();
        _mockMapSettings.Setup(x => x.Value).Returns(new MapSettings { N = 10, M = 10 });

        var mockAppSettings = new Mock<IOptions<AppSettings>>();
        mockAppSettings.Setup(x => x.Value).Returns(new AppSettings 
        { 
            ParallelLimit = 2, 
            DriversToSearchCount = 5 
        });

        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockLogger = new Mock<ILogger<DriverLocateService>>();
        
        _service = new DriverLocateService(_mockMapSettings.Object, mockAppSettings.Object, _mockHttpClientFactory.Object, _mockLogger.Object);
    }

    [Test]
    public async Task AddOrUpdateDriverAsync_ValidCoordinates_AddsSuccessfully()
    {
        var request = new DriverData { Id = 1, X = 5, Y = 5 };
        var result = await _service.AddOrUpdateDriverAsync(request);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Message, Is.EqualTo("Координаты успешно добавлены"));
        Assert.That(result.StatusCode, Is.EqualTo(200));
    }

    [Test]
    public async Task AddOrUpdateDriverAsync_OutOfBounds_ReturnsBadRequest()
    {
        var request = new DriverData { Id = 1, X = 15, Y = 5 };
        var result = await _service.AddOrUpdateDriverAsync(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("Координаты некорректны"));
        Assert.That(result.StatusCode, Is.EqualTo(400));
    }

    [Test]
    public async Task AddOrUpdateDriverAsync_MultipleDriversInSameCell_Succeeds()
    {
        await _service.AddOrUpdateDriverAsync(new DriverData { Id = 1, X = 5, Y = 5 });
        var request = new DriverData { Id = 2, X = 5, Y = 5 }; // Same coordinates, different ID

        var result = await _service.AddOrUpdateDriverAsync(request);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Message, Is.EqualTo("Координаты успешно добавлены")); // Should succeed, not fail
        Assert.That(result.StatusCode, Is.EqualTo(200));
    }

    [Test]
    public async Task AssignDriverToOrderAsync_OrderOutOfBounds_ReturnsError()
    {
        var request = new OrderRequest { OrderId = 1, X = 99, Y = 5 };
        var result = await _service.AssignDriverToOrderAsync(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.ErrorMessage, Is.EqualTo("Координаты некорректны"));
    }

    [Test]
    public async Task AssignDriverToOrderAsync_NoDrivers_ReturnsError()
    {
        var request = new OrderRequest { OrderId = 1, X = 5, Y = 5 };
        var result = await _service.AssignDriverToOrderAsync(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.ErrorMessage, Is.EqualTo("Свободных водителей нет"));
        Assert.That(result.Response, Is.Null);
    }

    [Test]
    public async Task AssignDriverToOrderAsync_ExternalApiFails_FallsBackToDotNetRandom()
    {
        await _service.AddOrUpdateDriverAsync(new DriverData { Id = 1, X = 5, Y = 5 });
        await _service.AddOrUpdateDriverAsync(new DriverData { Id = 2, X = 6, Y = 5 });
        var request = new OrderRequest { OrderId = 1, X = 5, Y = 5 };

        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("API is down"));

        var httpClient = new HttpClient(mockHttpMessageHandler.Object);
        _mockHttpClientFactory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

        var result = await _service.AssignDriverToOrderAsync(request);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Response, Is.Not.Null);
        Assert.That(result.Response.DriverId, Is.EqualTo(1).Or.EqualTo(2)); 
    }

    [Test]
    public async Task FindNearestDriversAsync_ValidRequest_ReturnsResults()
    {
        var request = new SearchRequestData 
        { 
            N = 10, M = 10, 
            OrderX = 5, OrderY = 5, 
            Count = 1, 
            Algorithm = "AStar",
            Drivers = new List<DriverData> { new DriverData { Id = 1, X = 5, Y = 5 } }
        };

        var result = await _service.FindNearestDriversAsync(request);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.AllResults, Has.Count.EqualTo(1));
        Assert.That(result.AllResults[0].AlgorithmName, Is.EqualTo("AStar"));
        Assert.That(result.AllResults[0].Results, Has.Count.EqualTo(1));
    }
}