using AgriRental.Application;
using AgriRental.Grpc.Services;
using AgriRental.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddGrpc();

// Add Application and Infrastructure services
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
app.MapGrpcService<MachineGrpcService>();
app.MapGrpcService<BookingGrpcServiceImpl>();

app.MapGet("/", () => "AgriRental gRPC service is running. Use a gRPC client to communicate.");

app.UseSerilogRequestLogging();

try
{
    Log.Information("Starting AgriRental gRPC Service");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
