using Microsoft.Extensions.Configuration;

namespace BurgerPanelBL.Settings;

public class AppSettings : IAppSettings
{
    private readonly IConfiguration _configuration;

    public AppSettings(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public AppSettings()
    {
    }

    public string BaseUrl => _configuration["AppSettings:BaseUrl"] ?? "https://localhost:7160";
}