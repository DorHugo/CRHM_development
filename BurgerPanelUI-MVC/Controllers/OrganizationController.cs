using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]")]
public class OrganizationController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly IFacilitationManager _facilitationManager;
    private readonly UserManager _userManger;

    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager, IPanelManager panelManager, IFacilitationManager facilitationManager, UserManager userManger)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
        _userManger = userManger;
    }


    public async Task<ViewResult> RekrutingDashboard()
    {
        var user = await _userManger.GetUserAsync(User);
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);
        
        List<PanelRecruitmentsModel> panelRecruitments = new List<PanelRecruitmentsModel>();
        
       foreach (var panel in panels)
        {
            var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panel.PanelId);
            var dto = new PanelRecruitmentsModel()
            {
                Panel = panel,
                Recruitments = recruitment
            };
            panelRecruitments.Add(dto);
        }
        
        return View(panelRecruitments);
    }
    
    
    [Route("Rekruting/{panelId}")]
    public ViewResult Rekruting(Guid panelId)
    {
        var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panelId);
        if (recruitment == null)
        {
            var newRecruitment = new Recruitment()
            {
                Panel = _panelManager.GetByIdAsync(panelId).Result
            };
            _recruitmentManager.AddAsync(newRecruitment);
            return View(newRecruitment);
        }
        
        return View(recruitment);
    }
        
    [Route("Loting/{recruitmentId}")]
    public ViewResult Loting(Guid recruitmentId)
    {
        var recruitment = _recruitmentManager.GetByIdAsync(recruitmentId).Result;
        return View(recruitment);
    }

    [Route("Codes")]
    public ViewResult Codes()
    {
        ViewBag.code = _recruitmentManager.GetRecruitment().RecruitmentId;
        return View();
    }
    
    [Route("Mails/{recruitmentId}")]
    public ViewResult Mails(Guid recruitmentId)
    {
        return View(new EmailViewModel()
        {
            RecruitmentId = recruitmentId,
            Subject = $"You have been selected too participate in the panel about ...",
            Body = "Congratulations, you will get more details in 1 - 2 weeks. If you are not available, please contact the organisator of this panel."
        });
    }

    
    [Route("Verslagen")]
    public async Task<ViewResult> Verslagen()
    {
        var documenten = _organizationManager.GetAllDocuments();
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();

        return View(documenten);
    }
    [Route("Dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var totalAdviezen = _organizationManager.GetAllDocuments().Count();
        var actievePanels = await _panelManager.GetAllAsync().CountAsync();
        var laatsteFacilitation = await _facilitationManager.GetAllAsync().LastAsync();

        var model = new DashboardViewModel
        {
            AantalAdviezen = totalAdviezen,
            ActievePanels = actievePanels,
            LaatsteFacilitation = laatsteFacilitation,
        };
        return View(model);
    }
    [Route("SendMail")]
    public RedirectToActionResult SendMail(EmailViewModel emailViewModel)
    {
        var recruitment = _recruitmentManager.GetRecruitmentWithPanelAndParticipants(emailViewModel.RecruitmentId);
        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment, emailViewModel.Subject,emailViewModel.Body);
        
        return RedirectToAction("Mails", new { recruitmentId = emailViewModel.RecruitmentId });
    }
}