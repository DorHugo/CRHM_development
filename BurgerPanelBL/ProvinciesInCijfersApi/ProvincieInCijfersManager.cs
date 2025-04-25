using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BurgerPanelBL.ProvinciesInCijfersApi;

public class ProvincieInCijfersManager
{
    private readonly ProvincieInCijfersApiClient _apiClient;

    public ProvincieInCijfersManager(HttpClient client, IConfiguration configuration, ILogger<ProvincieInCijfersApiClient> logger, IDistributedCache memoryCache)
    {
        _apiClient = new ProvincieInCijfersApiClient(client, configuration, logger, memoryCache);
    }

    public async Task<string> GetGemeenteCode(string gemeenteNaam)
    {
        List<GemeentesValueItem> gemeentes = await _apiClient.GetGemeentes();
        var gemeente = gemeentes.Find(item => item.Name == gemeenteNaam);
        if (gemeente == null)
        {
            gemeentes = await _apiClient.GetGemeentes(cancellationToken: CancellationToken.None,false);
            gemeente = gemeentes.Find(item => item.Name == gemeenteNaam);
        }

        return gemeente != null ? gemeente.ExternalCode : String.Empty;
    }

    public async Task<int[]> GetAmountOfPeopleWithAgesFromGemeenteWithStepsOf10Async(string gemeenteCode)
    {
        int[] peopleWithAges = new int[5];
        peopleWithAges[0] = await _apiClient.GetAge0To19ByGemeenteAsync(gemeenteCode);
        peopleWithAges[1] = await _apiClient.GetAge20To39ByGemeenteAsync(gemeenteCode);
        peopleWithAges[2] = await _apiClient.GetAge40To59ByGemeenteAsync(gemeenteCode);
        peopleWithAges[3] = await _apiClient.GetAge60To79ByGemeenteAsync(gemeenteCode);
        peopleWithAges[4] = await _apiClient.GetAge80PlusByGemeenteAsync(gemeenteCode);
        return peopleWithAges;
    }

    public Task<int> GetAmountOfPeopleWithBelgianNationalityInGemeente(string gemeentcode)
    {
        return _apiClient.GetBelgischeNationaliteitAsync(gemeentcode);
    }

    public Task<int> GetAmountOfResidentsOfGemeente(string gemeenteCode)
    {
        return _apiClient.GetAmountOfResidentsInGemeente(gemeenteCode);
    }

    public async Task<int> GetPercentageMalePopFromGemeente(string gemeenteCode)
    {
        var resultsInNumbers = await _apiClient.GetAmountOfMenAndWomenInGemeente(gemeenteCode);
        return (int)(resultsInNumbers[0] / ((double)resultsInNumbers[1] + resultsInNumbers[0]) * 100);
    }

    public Task<int> GetAmountOfPeopleWithBelgianHeritageInGemeente(string gemeentcode)
    {
        return _apiClient.GetBelgianHeritageByGemeenteAsync(gemeentcode);
    }

    public Task<int> GetAmountOfResidentsWithEuHeritageInGemeente(string gemeentcode)
    {
        return _apiClient.GetEuHeritageByGemeenteAsync(gemeentcode);
    }

    public Task<int> GetAmountOfResidentsWithNonEuHeritageInGemeente(string gemeentcode)
    {
        return _apiClient.GetNonEuHeritageByGemeenteAsync(gemeentcode);
    }
}