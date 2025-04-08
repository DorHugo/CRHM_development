using System.Text;
using System.Text.Json;
using BurgerPanelBL.ManagerInterfaces;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelBL.ManagerImplementations;

public class AiManager : IAiManager
{
    private readonly string _geminiApiKey;
    private readonly HttpClient _httpClient;

    public AiManager(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _geminiApiKey = configuration["GEMINI_API_KEY"] ??
                        throw new InvalidOperationException("GEMINI_API_KEY is required");
    }

    public async Task<string> SummarizeDocument(string documentText)
    {
        var prompt = $@"Please summarize this document. 
                          Focus on key points and main ideas. Document:
                          {documentText}";

        return await GetAiResponse(prompt);
    }

    private async Task<string> GetAiResponse(string message)
    {
        try
        {
            var url =
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_geminiApiKey}";
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = message }
                        }
                    }
                }
            };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<GeminiResponse>(jsonResponse);

            return result?.candidates?[0]?.content?.parts?[0]?.text ?? "No response";
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }


    private class GeminiResponse
    {
        public Candidate[] candidates { get; set; }
    }

    private class Candidate
    {
        public Content content { get; set; }
    }

    private class Content
    {
        public Part[] parts { get; set; }
    }

    private class Part
    {
        public string text { get; set; }
    }
}