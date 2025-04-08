using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

public class FilesController : Controller
{
    private readonly CloudStorageService _cloudStorageService;
    private readonly DocumentProcessor _documentProcessor;
    private readonly IOrganizationManager _organizationManager;

    public FilesController(CloudStorageService cloudStorageService, DocumentProcessor documentProcessor, IOrganizationManager organizationManager)
    {
        _cloudStorageService = cloudStorageService;
        _documentProcessor = documentProcessor;
        _organizationManager = organizationManager;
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
    
    [HttpGet]
    public async Task<IActionResult> GetPdf(Guid id)
    {
        var doc = _organizationManager.GetDocumentById(id); 
        return File(doc.PdfData, "application/pdf", $"{doc.Title}.pdf");
    }
    
}