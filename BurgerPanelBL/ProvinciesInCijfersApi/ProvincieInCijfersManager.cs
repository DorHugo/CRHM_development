using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BurgerPanelBL.ProvinciesInCijfersApi;

public class ProvincieInCijfersManager
{
    private readonly ProvincieInCijfersApiClient _apiClient;

    public ProvincieInCijfersManager(HttpClient client, IConfiguration configuration, ILogger<ProvincieInCijfersApiClient> logger)
    {
        _apiClient = new ProvincieInCijfersApiClient(client, configuration, logger);
    }

    public async Task<string> GetGemeenteCode(string gemeenteNaam)
    {
        List<GemeentesValueItem> gemeentes = await _apiClient.GetGemeentes();
        var gemeente = gemeentes.Find(item => item.Name == gemeenteNaam);

        return gemeente != null ? gemeente.ExternalCode : String.Empty;
    }
}