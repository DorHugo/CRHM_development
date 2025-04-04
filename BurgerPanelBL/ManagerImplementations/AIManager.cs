using System.Text;
using System.Text.Json;
using BurgerPanelBL.ManagerInterfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Configuration;
using UglyToad.PdfPig;

namespace BurgerPanelBL.ManagerImplementations;

public class AiManager : IAiManager
{
    private readonly string _geminiApiKey;
    private readonly HttpClient _httpClient;

    /*
     * public async Task<IActionResult> UploadFile(IFormFile file)
{
    using (var memoryStream = new MemoryStream())
    {
        await file.CopyToAsync(memoryStream);
        byte[] fileBytes = memoryStream.ToArray();
        var summarizer = new DocumentSummarizer("YOUR_API_KEY");
        string summary = await summarizer.ProcessDocument(fileBytes, Path.GetExtension(file.FileName));
        return Ok(summary);
    }
}

dotnet add package Microsoft.IO.RecyclableMemoryStream # Efficient memory management
     */

    public AiManager(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _geminiApiKey = configuration["GEMINI_API_KEY"] ??
                        throw new InvalidOperationException("GEMINI_API_KEY is required");
    }

    public async Task<string> ProcessDocument(byte[] fileContent, string fileExtension)
    {
        string text;
        switch (fileExtension.ToLower())
        {
            case ".pdf":
                text = ReadPdfFile(fileContent);
                break;
            case ".docx":
                text = ReadWordDocument(fileContent);
                break;
            default:
                throw new NotSupportedException("Unsupported file format");
        }

        return await SummarizeContent(text);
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

    private async Task<string> SummarizeDocument(string documentText)
    {
        var prompt = $@"Please summarize this document. 
                          Focus on key points and main ideas. Document:
                          {documentText}";

        return await GetAiResponse(prompt);
    }

    private async Task<string> SummarizeContent(string text)
    {
        if (text.Length > 15000)
            text = text.Substring(0, 15000); // token limit is 15 000, anything above that and it doesn't work

        return await SummarizeDocument(text);
    }

    private string ReadPdfFile(byte[] pdfBytes)
    {
        var document = PdfDocument.Open(pdfBytes);
        var text = new StringBuilder();

        foreach (var page in document.GetPages()) text.AppendLine(page.Text);

        return text.ToString();
    }

    private string ReadWordDocument(byte[] docxBytes)
    {
        using (var stream = new MemoryStream(docxBytes))
        using (var doc = WordprocessingDocument.Open(stream, false))
        {
            var body = (doc.MainDocumentPart ?? throw new NullReferenceException("MainDocumentPart cannot be null"))
                .Document.Body;
            if (body == null) return string.Empty;

            var text = new StringBuilder();
            foreach (var para in body.Elements<Paragraph>()) text.AppendLine(para.InnerText);

            return text.ToString();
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