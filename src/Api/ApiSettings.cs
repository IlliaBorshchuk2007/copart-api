namespace Api;
public sealed class ApiSettings
{
    public const string SectionName = "Api";
    public string[] AllowedOrigins { get; set; } = [];
}
