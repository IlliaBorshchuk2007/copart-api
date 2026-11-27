using Api;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddApiServices();

var app = builder.Build();
await app.Services.ApplyDatabaseMigrationsAsync();
app.MapControllers();
app.Run();

public partial class Program { }
