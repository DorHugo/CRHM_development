using System.Text;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using UglyToad.PdfPig;

namespace BurgerPanelBL;

public class DocumentProcessor
{
    private readonly IAiManager _aiManager;

    public DocumentProcessor(IConfiguration configuration, IHttpClientFactory httpClientFactory, ILogger<AiManager> logger)
    {
        _aiManager = new AiManager(configuration,  httpClientFactory, logger);
    }

    public async Task<string> ProcessDocument(byte[] fileContent, string fileExtension,bool summarize)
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
            case ".txt":
                text = ReadTextFile(fileContent);
                break;
            default:
                throw new NotSupportedException("Unsupported file format");
        }
          if(summarize)
              return await SummarizeContent(text);
          
          return text;
    }

    private string ReadTextFile(byte[] fileContent)
    {
        using (var stream = new MemoryStream(fileContent))
        using (var reader = new StreamReader(stream, true))
        {
            return reader.ReadToEnd();
        }
    }

    private async Task<string> SummarizeContent(string text)
    {
        if (text.Length > 15000)
            text = text.Substring(0, 15000); // token limit is 15 000, anything above that and it doesn't work

        return await _aiManager.SummarizeDocument(text);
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
}