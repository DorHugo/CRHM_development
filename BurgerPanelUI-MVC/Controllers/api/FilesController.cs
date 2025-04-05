using BurgerPanelBL;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

public class FilesController : Controller
{
    private readonly CloudStorageService _cloudStorageService;
    private readonly DocumentProcessor _documentProcessor;

    public FilesController(CloudStorageService cloudStorageService, DocumentProcessor documentProcessor)
    {
        _cloudStorageService = cloudStorageService;
        _documentProcessor = documentProcessor;
    }

    [HttpPost]
    public async Task<ActionResult> UploadFile(IFormFile file)
    {
        //TODO implement method too handle large files
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var response = await _documentProcessor.ProcessDocument(memoryStream.ToArray(), ".pdf");
        //var url = _cloudStorageService.UploadFileToBucket(memoryStream);
        return Ok(new { response });
    }

    public IActionResult Upload()
    {
        return View("Upload");
    }
}