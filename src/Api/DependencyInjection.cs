using Api.Errors;
namespace Api;
public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddProblemDetails();
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddOpenApi();
        services.AddOptions<ApiSettings>().Bind(configuration.GetSection(ApiSettings.SectionName))
            .Validate(settings => settings.AllowedOrigins.All(origin => Uri.TryCreate(origin,UriKind.Absolute,out var uri)
                && (uri.Scheme == "http" || uri.Scheme == "https") && uri.AbsolutePath == "/"),"Origins must be absolute HTTP(S) origins.")
            .ValidateOnStart();
        var settings = configuration.GetSection(ApiSettings.SectionName).Get<ApiSettings>() ?? new ApiSettings();
        services.AddCors(options => options.AddPolicy("Client",policy => {
            if (settings.AllowedOrigins.Length > 0) policy.WithOrigins(settings.AllowedOrigins).AllowAnyHeader().AllowAnyMethod();
        }));
        return services;
    }
}
