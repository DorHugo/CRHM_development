using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BurgerPanelBL.ProvinciesInCijfersApi;
public class ProvincieInCijfersApiClient
{
    private readonly string _baseUrl = "https://provincies.incijfers.be/jiveservices/odata/";
    private readonly HttpClient _client;
    private readonly ILogger<ProvincieInCijfersApiClient> _logger;

    public ProvincieInCijfersApiClient(HttpClient client, IConfiguration configuration, ILogger<ProvincieInCijfersApiClient> logger)
    {
        _client = client;
        _logger = logger;
        var apiKey = configuration["ApiKeyProvinciesInCijfers"] ?? string.Empty;
        client.DefaultRequestHeaders.Add("apikey", apiKey);
    }

    internal async Task<List<GemeentesValueItem>> GetGemeentes(CancellationToken cancellationToken = default)
    {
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
    [JsonPropertyName("@odata.context")]
    public string ODataContext { get; set; }

    [JsonPropertyName("value")]
    public List<TEntity> Value { get; set; }
}

internal class DemografischeDataValueItem
{
    [JsonPropertyName("@odata.type")]
    public string ODataType { get; set; }

    [JsonPropertyName("@odata.id")]
    public string ODataId { get; set; }

    [JsonPropertyName("ExternalCode")]
    public string ExternalCode { get; set; }

    [JsonPropertyName("GeoLevel")]
    public string GeoLevel { get; set; }

    [JsonPropertyName("PeriodLevel")]
    public string PeriodLevel { get; set; }

    [JsonPropertyName("Period")]
    public string Period { get; set; }

    [JsonPropertyName("ValueString")]
    public string ValueString { get; set; }

    [JsonPropertyName("CubeMemberValue")]
    public string CubeMemberValue { get; set; }
}

internal class GemeentesValueItem
{
    [JsonPropertyName("@odata.type")]
    public string ODataType { get; set; }
    
    [JsonPropertyName("@odata.id")]
    public string ODataId { get; set; }
    
    [JsonPropertyName("ExternalCode")]
    public string ExternalCode { get; set; }
    
    [JsonPropertyName("Name")]
    public string Name { get; set; }
    
    [JsonPropertyName("Description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("PointX")]
    public double PointX { get; set; }
    
    [JsonPropertyName("PointY")]
    public double PointY { get; set; }
}