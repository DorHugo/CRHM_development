using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[Route("{tenant}/[controller]")]
public class FilesController : Controller
{
    private readonly CloudStorageService _cloudStorageService;
    private readonly DocumentProcessor _documentProcessor;
    private readonly IOrganizationManager _organizationManager;

    public FilesController(CloudStorageService cloudStorageService, DocumentProcessor documentProcessor,
        IOrganizationManager organizationManager)
    {
        _cloudStorageService = cloudStorageService;
        _documentProcessor = documentProcessor;
        _organizationManager = organizationManager;
    }

    [HttpPost("UploadFile")]
    [Authorize(Roles = "Organisatie")]
    public async Task<ActionResult> UploadFile(IFormFile file)
    {
        var fileType = string.Empty;

        switch (file.ContentType)
        {
            case "application/pdf":
                fileType = ".pdf";
                break;
            case "application/.docx":
                fileType = ".docx";
                break;
            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                fileType = ".docx";
                break;
            case "text/plain":
                fileType = ".txt";
                break;
        }

        //TODO implement method too handle large files
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var response = await _documentProcessor.ProcessDocument(memoryStream.ToArray(), fileType,true);
        //var url = _cloudStorageService.UploadFileToBucket(memoryStream);
        return Ok(new { response });
    }

    public IActionResult Upload()
    {
        return View("Upload");
    }

    [HttpGet("GetFile")]
    [Authorize(Roles = "Organisatie,Admin")]
    public Task<IActionResult> GetFile(Guid id)
    {
        var doc = _organizationManager.GetDocumentById(id);
        var (extension, mimeType) = doc.FileType.ToLower() switch
        {
            ".pdf" => (".pdf", "application/pdf"),
            ".docx" => (".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"),
            ".txt" => (".txt", "text/plain"),
            _ => throw new NotSupportedException("Unsupported file type")
        };

        return Task.FromResult<IActionResult>(File(
            doc.Data,
            mimeType,
            $"{doc.Title}{extension}"
        ));
    }
}