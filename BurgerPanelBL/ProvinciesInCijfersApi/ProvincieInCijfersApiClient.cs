using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace BurgerPanelBL.ProvinciesInCijfersApi;

public class ProvincieInCijfersApiClient
{
    private readonly string _baseUrl = "https://provincies.incijfers.be/jiveservices/odata/";
    private readonly HttpClient _client;
    private readonly ILogger<ProvincieInCijfersApiClient> _logger;
    private ODataResponse<GemeentesValueItem>? _gemeentesCached;

    public ProvincieInCijfersApiClient(HttpClient client, IConfiguration configuration,
        ILogger<ProvincieInCijfersApiClient> logger)
    {
        _client = client;
        _logger = logger;
        var apiKey = configuration["ApiKeyProvinciesInCijfers"] ?? string.Empty;
        client.DefaultRequestHeaders.Add("apikey", apiKey);
    }

    internal async Task<int> GetAmountOfResidentsInGemeente(string gemeenteCode)
    {
        string url =  $"{_baseUrl}Variables('v1111a_tot_bevolking')/GeoLevels('gemeente')/PeriodLevels('year')/Periods('mrp')/Values?$filter=ExternalCode eq '{gemeenteCode}'";

        try
        {
            HttpResponseMessage response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            
            JObject result = JObject.Parse(content);
            int pop = 0;
            
            if (result["value"] is JArray popJson && popJson.Count > 0)
            {
                string valueString = popJson[0]["ValueString"]?.ToString();
                int.TryParse(valueString, out pop);
            }
            else
            {
                Console.WriteLine("No male data found for this municipality.");
            }
            return pop;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }
        return 0;
    }
    
    internal async Task<int[]> GetAmountOfMenAndWomenInGemeente(string gemeenteCode)
    {
        string period = "mrp";
        string urlMales =
            $"{_baseUrl}CubeVariables('kubus1112_bevolking')/DimItems('nationaliteit_3_landengroepen_1,geslacht_m')/GeoLevels('gemeente')/PeriodLevels('year')/Periods('{period}')/Values?$filter=ExternalCode eq '{gemeenteCode}'";
        string urlFemales =
            $"{_baseUrl}CubeVariables('kubus1112_bevolking')/DimItems('nationaliteit_3_landengroepen_1,geslacht_v')/GeoLevels('gemeente')/PeriodLevels('year')/Periods('{period}')/Values?$filter=ExternalCode eq '{gemeenteCode}'";
        try
        {
            HttpResponseMessage responseMales = await _client.GetAsync(urlMales);
            string jsonMales = await responseMales.Content.ReadAsStringAsync();

            HttpResponseMessage responseFemales = await _client.GetAsync(urlFemales);
            string jsonFemales = await responseFemales.Content.ReadAsStringAsync();

            JObject resultMales = JObject.Parse(jsonMales);
            JObject resultFemales = JObject.Parse(jsonFemales);

            int countMales = 0, countFemales = 0;

            if (resultMales["value"] is JArray maleItems && maleItems.Count > 0)
            {
                string valueString = maleItems[0]["ValueString"]?.ToString();
                int.TryParse(valueString, out countMales);
            }
            else
            {
                Console.WriteLine("No male data found for this municipality.");
            }

            if (resultFemales["value"] is JArray femaleItems && femaleItems.Count > 0)
            {
                string valueString = femaleItems[0]["ValueString"]?.ToString();
                int.TryParse(valueString, out countFemales);
            }
            else
            {
                Console.WriteLine("No female data found for this municipality.");
            }

            return [countMales, countFemales];
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during the API call:");
            Console.WriteLine(ex.Message);
        }

        return [];
    }

    internal async Task<List<GemeentesValueItem>> GetGemeentes(CancellationToken cancellationToken = default, bool useCache = true)
    {
        if (useCache && _gemeentesCached != null && _gemeentesCached.Value.Any())
        {
            return _gemeentesCached.Value;
        }
        
        string url = $"{_baseUrl}/GeoLevels('gemeente')/GeoItems";

        try
        {
            using var response = await _client.GetAsync(url, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to retrieve gemeentes. Status code: {StatusCode}", response.StatusCode);
                return new List<GemeentesValueItem>();
            }

            var options = s_jsonOptions;

            await using var contentStream = await response.Content
                .ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);

            var gemeentesResponse = await JsonSerializer
                .DeserializeAsync<ODataResponse<GemeentesValueItem>>(contentStream, options, cancellationToken)
                .ConfigureAwait(false);
            
            _gemeentesCached = gemeentesResponse;

            return gemeentesResponse?.Value ?? throw new Exception("Failed to deserialize gemeentes data");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Error retrieving gemeentes data from {Url}", url);
            return new List<GemeentesValueItem>();
        }
    }

    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        PropertyNameCaseInsensitive = false
    };
}

internal class ODataResponse<TEntity>
{
    [JsonPropertyName("@odata.context")] public string ODataContext { get; set; }

    [JsonPropertyName("value")] public List<TEntity> Value { get; set; }
}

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

internal class GemeentesValueItem
{
    [JsonPropertyName("@odata.type")] public string ODataType { get; set; }

    [JsonPropertyName("@odata.id")] public string ODataId { get; set; }

    [JsonPropertyName("ExternalCode")] public string ExternalCode { get; set; }

    [JsonPropertyName("Name")] public string Name { get; set; }

    [JsonPropertyName("Description")] public string? Description { get; set; }

    [JsonPropertyName("PointX")] public double PointX { get; set; }

    [JsonPropertyName("PointY")] public double PointY { get; set; }
}