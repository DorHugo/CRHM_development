using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace BurgerPanelBL.ProvinciesInCijfersApi;

public class ProvincieInCijfersApiClient : IProvincieInCijfersApiClient
{
    private const string BaseUrlPath = "https://provincies.incijfers.be/jiveservices/odata/";
    private readonly HttpClient _client;
    private readonly ILogger<ProvincieInCijfersApiClient> _logger;
    private readonly IDistributedCache _cache;
    private readonly TimeSpan _cacheExpirationTimeAbsolute = TimeSpan.FromMinutes(45);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private const string GemeentesCacheKey = "Gemeentes";
    private const string MostRecentPeriod = "mrp";

    public ProvincieInCijfersApiClient(
        HttpClient client,
        IConfiguration configuration,
        ILogger<ProvincieInCijfersApiClient> logger,
        IDistributedCache cache)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));

        var apiKey = configuration["ApiKeyProvinciesInCijfers"]
                     ?? throw new InvalidOperationException(
                         "API key voor Provincies In Cijfers is niet geconfigureerd");

        client.DefaultRequestHeaders.Add("apikey", apiKey);
    }

    #region Distributed Cache Helpers

    private async Task<T?> GetFromCacheAsync<T>(string key, CancellationToken cancellationToken)
    {
        try
        {
            var cachedData = await _cache.GetAsync(key, cancellationToken);
            if (cachedData == null) return default;

            return JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(cachedData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij ophalen van cache item met key {Key}", key);
            return default;
        }
    }

    private async Task SetCacheAsync<T>(string key, T value, CancellationToken cancellationToken)
    {
        try
        {
            var serializedData = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value));
            var options = new DistributedCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(15),
                AbsoluteExpirationRelativeToNow = _cacheExpirationTimeAbsolute
            };

            await _cache.SetAsync(key, serializedData, options, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij opslaan van cache item met key {Key}", key);
        }
    }

    #endregion

    #region Positie in huishouden
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'lid van collectief huishouden' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetCollectiveHouseholdMemberByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_coll";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'andere persoon (in ander type huishouden)' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetOtherPersonInHouseholdByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_ove";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp"; 

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'inwonende andere persoon' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetResidentOtherPersonByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_inw_and";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp"; 

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'kind bij ongehuwd samenwonend paar' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetChildWithUnmarriedCoupleByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_kind_sp";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp";  

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'ongehuwd samenwonend zonder kinderen' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetUnmarriedWithoutChildrenByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_sam_zk";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp";  

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'ongehuwd samenwonend met kind(eren)' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetUnmarriedWithChildrenByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_sam_mk";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp"; 

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal personen in de positie 'kind bij gehuwd paar' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetChildAtMarriedCoupleByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_kind_gp";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp";  

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal huishoudens 'gehuwd zonder kinderen' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetMarriedWithoutChildrenByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_geh_zk";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp"; 

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal huishoudens 'gehuwd met kind(eren)' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetMarriedWithChildrenByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_geh_mk";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp"; 

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal kinderen bij alleenstaande ouder op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetChildrenWithSingleParentByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_kind_allst";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    /// <summary>
    /// Haalt het aantal huishoudenstype 'alleenstaande ouder' op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetSingleParentHouseholdsByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1114a_allst_oud";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp";  

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    
    /// <summary>
    /// Haalt het aantal alleenwonende huishoudens op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetAloneLivingHouseholdsByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable    = "v1115a_alleenw";
        const string geoLevel    = "gemeente";
        const string periodLevel = "year";
        const string period      = "mrp"; 

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }
    
    #endregion
    
    #region Leeftijden

    /// <summary>
    /// Haalt het aantal inwoners 0–19 jaar op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetAge0To19ByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1111a_0_19";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners 20–39 jaar op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetAge20To39ByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1111a_20_39";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners 40–59 jaar op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetAge40To59ByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1111a_40_59";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners 60–79 jaar op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetAge60To79ByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1111a_60_79";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners 80 jaar en ouder op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetAge80PlusByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1111a_80p";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    #endregion
    
    #region Heritage en Nationaliteiten

    /// <summary>
    /// Haalt het aantal inwoners met niet-EU herkomst op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetNonEuHeritageByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1116a_neu_herk";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners met EU-herkomst op voor een specifieke gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetEuHeritageByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1116a_eu_herk";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners met Belgische herkomst op voor een gemeente, altijd voor de meest recente periode.
    /// </summary>
    public async Task<int> GetBelgianHeritageByGemeenteAsync(
        string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        const string variable = "v1116a_bel_herk";
        const string geoLevel = "gemeente";
        const string periodLevel = "year";
        const string period = "mrp";

        return await GetSingleValueAsync(
            variable,
            geoLevel,
            periodLevel,
            period,
            gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners met niet-Europese nationaliteit op
    /// </summary>
    public Task<int> GetNietEuropeseNationaliteitAsync(string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        return GetSingleValueAsync("v1118a_neu_nat", "gemeente", "year", MostRecentPeriod, gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners met Europese nationaliteit op
    /// </summary>
    public Task<int> GetEuropeseNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default)
    {
        return GetSingleValueAsync("v1118a_eu_nat", "gemeente", "year", MostRecentPeriod, gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners met niet-Belgische nationaliteit op
    /// </summary>
    public Task<int> GetNietBelgischeNationaliteitAsync(string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        return GetSingleValueAsync("v1118a_niet_belg_nat", "gemeente", "year", MostRecentPeriod, gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal inwoners met Belgische nationaliteit op
    /// </summary>
    public Task<int> GetBelgischeNationaliteitAsync(string gemeenteCode, CancellationToken cancellationToken = default)
    {
        return GetSingleValueAsync("v1118a_bel_nat", "gemeente", "year", MostRecentPeriod, gemeenteCode,
            cancellationToken);
    }

    #endregion

    /// <summary>
    /// Haalt het totaal aantal inwoners in een gemeente op
    /// </summary>
    public Task<int> GetAmountOfResidentsInGemeente(string gemeenteCode, CancellationToken cancellationToken = default)
    {
        return GetSingleValueAsync("v1111a_tot_bevolking", "gemeente", "year", MostRecentPeriod, gemeenteCode,
            cancellationToken);
    }

    /// <summary>
    /// Haalt het aantal mannen en vrouwen in een gemeente op
    /// </summary>
    public async Task<int[]> GetAmountOfMenAndWomenInGemeente(string gemeenteCode,
        CancellationToken cancellationToken = default)
    {
        string cacheKey = $"MenAndWomen_{gemeenteCode}";

        var cachedResult = await GetFromCacheAsync<int[]>(cacheKey, cancellationToken);
        if (cachedResult != null)
        {
            return cachedResult;
        }

        try
        {
            string urlMales =
                $"{BaseUrlPath}CubeVariables('kubus1112_bevolking')/DimItems('nationaliteit_3_landengroepen_1,geslacht_m')/GeoLevels('gemeente')/PeriodLevels('year')/Periods('{MostRecentPeriod}')/Values?$filter=ExternalCode eq '{gemeenteCode}'";
            string urlFemales =
                $"{BaseUrlPath}CubeVariables('kubus1112_bevolking')/DimItems('nationaliteit_3_landengroepen_1,geslacht_v')/GeoLevels('gemeente')/PeriodLevels('year')/Periods('{MostRecentPeriod}')/Values?$filter=ExternalCode eq '{gemeenteCode}'";

            var malesTask = GetValueFromApiAsync(urlMales, cancellationToken);
            var femalesTask = GetValueFromApiAsync(urlFemales, cancellationToken);

            await Task.WhenAll(malesTask, femalesTask);

            int countMales = malesTask.Result;
            int countFemales = femalesTask.Result;

            var result = new[] { countMales, countFemales };

            await SetCacheAsync(cacheKey, result, cancellationToken);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij ophalen van aantal mannen en vrouwen voor gemeente {GemeenteCode}",
                gemeenteCode);
            return new[] { 0, 0 };
        }
    }

    /// <summary>
    /// Haalt de lijst van gemeentes op
    /// </summary>
    public async Task<List<GemeentesValueItem>> GetGemeentes(CancellationToken cancellationToken = default,
        bool useCache = true)
    {
        if (useCache)
        {
            var cachedGemeentes =
                await GetFromCacheAsync<List<GemeentesValueItem>>(GemeentesCacheKey, cancellationToken);
            if (cachedGemeentes != null)
            {
                return cachedGemeentes;
            }
        }

        string url = $"{BaseUrlPath}GeoLevels('gemeente')/GeoItems";

        try
        {
            using var response = await _client.GetAsync(url, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            await using var contentStream =
                await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

            var gemeentesResponse = await JsonSerializer
                .DeserializeAsync<ODataResponse<GemeentesValueItem>>(contentStream, JsonOptions, cancellationToken)
                .ConfigureAwait(false);

            var result = gemeentesResponse?.Value ?? new List<GemeentesValueItem>();

            try
            {
                if (result.Count > 0)
                {
                    await SetCacheAsync(GemeentesCacheKey, result, cancellationToken);
                }
            }
            catch (RedisConnectionException ex)
            {
                _logger.LogWarning("Failed too cache gemeentes.");
            }

            return result;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij ophalen van gemeentes data van {Url}", url);
            return new List<GemeentesValueItem>();
        }
    }

    /// <summary>
    /// Generieke methode voor het ophalen van een enkele waarde uit de API
    /// </summary>
    private async Task<int> GetSingleValueAsync(
        string variable,
        string geoLevel,
        string periodLevel,
        string period,
        string externalCode,
        CancellationToken cancellationToken)
    {
        string cacheKey = $"{variable}_{externalCode}_{period}";

        var cachedValue = await GetFromCacheAsync<int>(cacheKey, cancellationToken);
        if (cachedValue != default)
        {
            return cachedValue;
        }

        string url =
            $"{BaseUrlPath}Variables('{variable}')/GeoLevels('{geoLevel}')/PeriodLevels('{periodLevel}')/Periods('{period}')/Values?$filter=ExternalCode eq '{externalCode}'";

        try
        {
            int value = await GetValueFromApiAsync(url, cancellationToken);
            await SetCacheAsync(cacheKey, value, cancellationToken);
            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fout bij ophalen van {Variable} voor {GeoLevel} {ExternalCode}",
                variable, geoLevel, externalCode);
            return -1;
        }
    }

    /// <summary>
    /// Haalt een waarde op uit de API
    /// </summary>
    private async Task<int> GetValueFromApiAsync(string url, CancellationToken cancellationToken)
    {
        var response = await _client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var jsonContent = await response.Content.ReadAsStringAsync(cancellationToken);

        using var doc = JsonDocument.Parse(jsonContent);
        var valueArray = doc.RootElement.GetProperty("value");

        if (valueArray.GetArrayLength() > 0)
        {
            var valueString = valueArray[0].GetProperty("ValueString").GetString();
            if (int.TryParse(valueString, out int result))
            {
                return result;
            }
        }

        throw new InvalidOperationException($"Geen geldige data gevonden voor URL: {url}");
    }
}

/// <summary>
/// Generieke klasse voor OData-responses
/// </summary>
internal class ODataResponse<TEntity>
{
    [JsonPropertyName("@odata.context")] public string ODataContext { get; set; }

    [JsonPropertyName("value")] public List<TEntity> Value { get; set; } = new();
}

/// <summary>
/// Model voor demografische data-items
/// </summary>
internal class DemografischeDataValueItem
{
    [JsonPropertyName("@odata.type")] public string ODataType { get; set; }

    [JsonPropertyName("@odata.id")] public string ODataId { get; set; }

    [JsonPropertyName("ExternalCode")] public string ExternalCode { get; set; }

    [JsonPropertyName("GeoLevel")] public string GeoLevel { get; set; }

    [JsonPropertyName("PeriodLevel")] public string PeriodLevel { get; set; }

    [JsonPropertyName("Period")] public string Period { get; set; }

    [JsonPropertyName("ValueString")] public string ValueString { get; set; }

    [JsonPropertyName("CubeMemberValue")] public string CubeMemberValue { get; set; }
}

/// <summary>
/// Model voor gemeente-items
/// </summary>
public class GemeentesValueItem
{
    [JsonPropertyName("@odata.type")] public string ODataType { get; set; }

    [JsonPropertyName("@odata.id")] public string ODataId { get; set; }

    [JsonPropertyName("ExternalCode")] public string ExternalCode { get; set; }

    [JsonPropertyName("Name")] public string Name { get; set; }

    [JsonPropertyName("Description")] public string? Description { get; set; }

    [JsonPropertyName("PointX")] public double PointX { get; set; }

    [JsonPropertyName("PointY")] public double PointY { get; set; }
}