using Api;
using Application;
using Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddApiServices(builder.Configuration);

var app = builder.Build();
await app.Services.ApplyDatabaseMigrationsAsync();
app.UseExceptionHandler();
app.UseCors("Client");
app.UseDefaultFiles();
app.UseStaticFiles();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Copart API v1");
        options.RoutePrefix = "swagger";
    });
    app.MapScalarApiReference();
}
app.MapControllers();
app.Run();

public partial class Program { }
