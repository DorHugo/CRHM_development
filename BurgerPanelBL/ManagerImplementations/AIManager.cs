using System.Net.Http.Json;
using BurgerPanelBL.ManagerInterfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace BurgerPanelBL.ManagerImplementations;

public interface IAiService
{
    string ServiceName { get; }
    Task<string> GetResponseAsync(string prompt);
}

public class AiManager(
    IConfiguration configuration,
    IHttpClientFactory httpClientFactory,
    ILogger<AiManager> logger)
    : IAiManager
{
    private readonly List<IAiService> _aiServices =
    [
        new OllamaService(httpClientFactory, configuration),
        new GeminiService(httpClientFactory, configuration)
    ];

    /// <summary>
    ///     Summarizes a document
    /// </summary>
    /// <param name="documentText"></param>
    /// <returns>The summarization of the document</returns>
    public async Task<string> SummarizeDocument(string documentText)
    {
        var prompt = $@"Please summarize this text. 
                      Focus on key points and main ideas. This is the text: 
                      {documentText}";

        return await GetAiResponseWithFallback(prompt);
    }

    /// <summary>
    ///     This returns the AI response to the description of the ticket. This is used to determine the priority of the ticket
    /// </summary>
    /// <param name="description"></param>
    /// <returns></returns>
    public async Task<SentimentResult> GetPriorityOfTicket(string description)
    {
        var prompt = $@"You are a customer-support sentiment analyzer. 
Your job is to read a support ticket description and output a JSON object where you assign the priority of a ticket to one of these fields:
  1. ""Priority"": one of ""Low"", ""Medium"", ""High"", ""Critical""
  2. ""score"": a numeric confidence between 0.0 (no confidence) and 1.0 (fully confident)
  3. ""explanation"": a brief (1–2 sentence) rationale of why you chose that sentiment.

Here is the ticket description to analyze:
---
{description}
---

Please only output valid JSON. For example:

{{
  ""sentiment"": ""Low"",
  ""Priority"": 0.87,
  ""explanation"": ""The customer is clearly frustrated by repeated system crashes and use of words like 'cannot' and 'crash' indicates strong negative emotion.""
}}";
        var filteredJsonString = (await GetAiResponseWithFallback(prompt)).Replace("json", "").Replace("```", "");
        return JsonConvert.DeserializeObject<SentimentResult>(filteredJsonString)!;
    }

    private async Task<string> GetAiResponseWithFallback(string prompt)
    {
        foreach (var service in _aiServices)
            try
            {
                var response = await service.GetResponseAsync(prompt);
                if (!string.IsNullOrWhiteSpace(response))
                    return response;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to get response from {Service}", service.ServiceName);
            }

        logger.LogError("All AI services failed");
        return "Unable to generate summary";
    }

    /// <summary>
    ///     used to parse the json of the AI that gets the priority of a ticket
    /// </summary>
    public class SentimentResult
    {
        public SentimentResult(decimal score, string priority, string explanation)
        {
            Score = score;
            Priority = priority;
            Explanation = explanation;
        }

        public required string Priority { get; set; }
        public decimal Score { get; set; }
        public required string Explanation { get; set; }
    }
}

public class OllamaService : IAiService
{
    private readonly HttpClient _httpClient;

    public OllamaService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient("Ollama");
        _httpClient.BaseAddress = new Uri(config["Ollama:BaseUrl"] ?? "http://localhost:11434");
        _httpClient.Timeout = TimeSpan.FromSeconds(config.GetValue<double>("Ollama:Timeout", 30));
    }

    public string ServiceName => "Ollama";

    /// <summary>
    ///     Gets the response of the local AI
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns>The response of the local AI</returns>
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

    private record OllamaResponse(string Response);
}

public class GeminiService : IAiService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;

    public GeminiService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient("Gemini");
        _httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
        _httpClient.Timeout = TimeSpan.FromSeconds(config.GetValue<double>("Gemini:Timeout", 60));
        _apiKey = config["GEMINI_API_KEY"] ??
                  throw new InvalidOperationException("Missing Gemini API key");
    }

    public string ServiceName => "Gemini";

    /// <summary>
    ///     Gets the response of gemini 2.0 flash
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns>Returns the response of gemini</returns>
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
            return result?.Candidates[0].Content.Parts[0].Text ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private record GeminiResponse(Candidate[] Candidates);

    private record Candidate(Content Content);

    private record Content(Part[] Parts);

    private record Part(string Text);
}