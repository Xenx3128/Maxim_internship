using MaximInternship_Csharp.Config;
using MaximInternship_Csharp.Middleware;
using MaximInternship_Csharp.Services;
using BenchmarkDotNet.Running;
using MaximInternship_Csharp.DriverLocate.Benchmark;

var builder = WebApplication.CreateBuilder(args);

// If "--benchmark" is passed, launch only benchmark and don't start the web server
if (args.Contains("--benchmark"))
{
    BenchmarkRunner.Run<DriverLocateBenchmark>();
    return;
}

// Standard start

// Bind settings from appsettings.json
builder.Services.Configure<MapSettings>(builder.Configuration.GetSection("MapSettings"));
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("Settings"));

// Add Controllers and Swagger support
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add HttpClient for external API calls (randomnumberapi.com)
builder.Services.AddHttpClient();

// Add service
builder.Services.AddSingleton<IDriverLocateService, DriverLocateService>();

var app = builder.Build();

// Add custom concurrency limit middleware BEFORE controllers to catch all incoming requests
app.UseMiddleware<ConcurrencyLimitMiddleware>();

// Enable Swagger UI in development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();