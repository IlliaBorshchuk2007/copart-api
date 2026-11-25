using Api;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddApiServices();

var app = builder.Build();
app.MapControllers();
app.Run();

public partial class Program { }
