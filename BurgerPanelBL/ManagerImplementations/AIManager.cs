using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BurgerPanelBL.ManagerInterfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BurgerPanelBL.ManagerImplementations;

public interface IAiService
{
    Task<string> GetResponseAsync(string prompt);
    string ServiceName { get; }
}

public class AiManager : IAiManager
{
    private readonly List<IAiService> _aiServices;
    private readonly ILogger<AiManager> _logger;

    public AiManager(
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        ILogger<AiManager> logger)
    {
        _logger = logger;
        
        _aiServices = new List<IAiService>
        {
            new OllamaService(httpClientFactory, configuration),
            new GeminiService(httpClientFactory, configuration)
        };
    }

    public async Task<string> SummarizeDocument(string documentText)
    {
        var prompt = $@"Please summarize this text. 
                      Focus on key points and main ideas. This is the text: 
                      {documentText}";

        return await GetAiResponseWithFallback(prompt);
    }

    private async Task<string> GetAiResponseWithFallback(string prompt)
    {
        foreach (var service in _aiServices)
        {
            try
            {
                var response = await service.GetResponseAsync(prompt);
                if (!string.IsNullOrWhiteSpace(response))
                    return response;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get response from {Service}", service.ServiceName);
            }
        }
        
        _logger.LogError("All AI services failed");
        return "Unable to generate summary";
    }
}

public class OllamaService : IAiService
{
    private readonly HttpClient _httpClient;
    public string ServiceName => "Ollama";

    public OllamaService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient("Ollama");
        _httpClient.BaseAddress = new Uri(config["Ollama:BaseUrl"] ?? "http://localhost:11434");
        _httpClient.Timeout = TimeSpan.FromSeconds(config.GetValue<double>("Ollama:Timeout", 30));
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        try
        {
            var request = new
            {
                model = "gemma:2b",
                prompt,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync("/api/generate", request);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadFromJsonAsync<OllamaResponse>();
            return jsonResponse?.Response ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private record OllamaResponse(string Response, bool Done);
}

public class GeminiService : IAiService
{
    private readonly HttpClient _httpClient;
    public string ServiceName => "Gemini";
    private readonly string _apiKey;

    public GeminiService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient("Gemini");
        _httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
        _httpClient.Timeout = TimeSpan.FromSeconds(config.GetValue<double>("Gemini:Timeout", 60));
        _apiKey = config["GEMINI_API_KEY"] ?? 
                 throw new InvalidOperationException("Missing Gemini API key");
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}",
                new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[] { new { text = prompt } }
                        }
                    }
                });

            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<GeminiResponse>();
            return result?.candidates?[0]?.content?.parts?[0]?.text ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private record GeminiResponse(Candidate[] candidates);
    private record Candidate(Content content);
    private record Content(Part[] parts);
    private record Part(string text);
}