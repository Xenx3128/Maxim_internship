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

// Add Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add service
builder.Services.AddScoped<IDriverLocateService, DriverLocateService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();