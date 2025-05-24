namespace BurgerPanelBL.ProvinciesInCijfersApi;

public interface IProvincieInCijfersApiClient
{
    Task<int> GetCollectiveHouseholdMemberByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetOtherPersonInHouseholdByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetResidentOtherPersonByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);

    Task<int> GetChildWithUnmarriedCoupleByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetUnmarriedWithoutChildrenByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetUnmarriedWithChildrenByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetChildAtMarriedCoupleByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetMarriedWithoutChildrenByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetMarriedWithChildrenByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);

    Task<int> GetChildrenWithSingleParentByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetSingleParentHouseholdsByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetAloneLivingHouseholdsByGemeenteAsync(string gemeenteCode,
        CancellationToken cancellationToken = default);

    Task<int> GetAge0To19ByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetAge20To39ByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetAge40To59ByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetAge60To79ByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetAge80PlusByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetNonEuHeritageByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetEuHeritageByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetBelgianHeritageByGemeenteAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetNietEuropeseNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetEuropeseNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetNietBelgischeNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetBelgischeNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int> GetAmountOfResidentsInGemeente(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<int[]> GetAmountOfMenAndWomenInGemeente(string gemeenteCode, CancellationToken cancellationToken = default);
    Task<List<GemeentesValueItem>> GetGemeentes(CancellationToken cancellationToken = default, bool useCache = true);
}