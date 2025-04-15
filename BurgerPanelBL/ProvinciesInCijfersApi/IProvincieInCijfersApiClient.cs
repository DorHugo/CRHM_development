namespace BurgerPanelBL.ProvinciesInCijfersApi;

public interface IProvincieInCijfersApiClient
{
    Task<int> GetNietEuropeseNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetEuropeseNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetNietBelgischeNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetBelgischeNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetAmountOfResidentsInGemeente(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int[]> GetAmountOfMenAndWomenInGemeente(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<List<GemeentesValueItem>> GetGemeentes(CancellationToken cancellationToken = default, bool useCache = true);
}