using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

public class FilesController : Controller
{
    private readonly IAiManager _aiManager;
    private readonly CloudStorageService _cloudStorageService;

    public FilesController(CloudStorageService cloudStorageService, IAiManager aiManager)
    {
        _cloudStorageService = cloudStorageService;
        _aiManager = aiManager;
    }

    [HttpPost]
    public async Task<ActionResult> UploadFile(IFormFile file)
    {
        using var memoryStream = new MemoryStream();
        file.CopyTo(memoryStream);
        var response = await _aiManager.ProcessDocument(memoryStream.ToArray(), ".pdf");
        //var url = _cloudStorageService.UploadFileToBucket(memoryStream);
        return Ok(new { response });
    }

    public IActionResult Upload()
    {
        return View("Upload");
    }
}