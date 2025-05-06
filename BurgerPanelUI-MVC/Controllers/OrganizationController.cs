using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
public class OrganizationController : Controller
{
    private readonly IFacilitationManager _facilitationManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly IQuestionManager _questionManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly UserManager _userManager;

    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager,
        IPanelManager panelManager, IFacilitationManager facilitationManager, UserManager userManager,
        IQuestionManager questionManager)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
        _userManager = userManager;
        _questionManager = questionManager;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("Pending")]
    public async Task<IActionResult> Pending()
    {
        var organizations = await _organizationManager.GetAllOrganizationsWithContactPerson();
        return View(organizations.ToList());
    }

    [HttpPost("Approve/{id}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id)
    {
        var organization = await _organizationManager.GetOrganizationWithContactPerson(id);
        if (organization == null) return NotFound();
        organization.IsActive = true;
        organization.ContactPersoon.IsActive = true;
        organization.ContactPersoon.LockoutEnabled = false;
        await _organizationManager.ChangeAsync(organization);
        var result = await _userManager.UpdateAsync(organization.ContactPersoon);
        return RedirectToAction(nameof(Pending));
    }

    [Route("RekrutingDashboard")]
    [Authorize(Roles = "Organisatie,Admin")]
    public async Task<ViewResult> RekrutingDashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);

        List<PanelRecruitmentsModel> panelRecruitments = new List<PanelRecruitmentsModel>();

        foreach (var panel in panels)
        {
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panel.PanelId);
                var dto = new PanelRecruitmentsModel()
                {
                    Panel = panel,
                    Recruitments = recruitment
                };
                panelRecruitments.Add(dto);
            }
        }

        return View(panelRecruitments);
    }


    [Route("Rekruting/{panelId}")]
    [Authorize(Roles = "Organisatie")]
    public ViewResult Rekruting(Guid panelId)
    {
        var panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult();
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();

        if (user == null || !panel.TenantId.Equals(user.TenantId))
        {
            return View(new RecruitmentViewModel());
        }

        var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panelId);
        var defaultQuestions = _questionManager.GetDefaultQuestions();

        if (recruitment == null)
        {
            var newRecruitment = new Recruitment()
            {
                Panel = panel
            };
            var extraQuestionGroup = new QuestionGroup()
            {
                RecruitmentId = newRecruitment.RecruitmentId,
                Name = "Extra Questions",
                isLotingGroup = false,
                isExtraQuestions = true,
            };
            newRecruitment.ExtraQuestions = extraQuestionGroup;
            _recruitmentManager.AddAsync(newRecruitment);
            return View(new RecruitmentViewModel()
            {
                RecruitmentId = newRecruitment.RecruitmentId,
                Gemeente = newRecruitment.Gemeente,
                SizeOfRecruitment = newRecruitment.SizeOfRecruitment,
                DefaultQuestions = defaultQuestions.Questions.Select(dq => new QuestionInfo()
                {
                    QuestionId = dq.QuestionId,
                    QuestionText = dq.QuestionText,
                    OptionIds = dq.Options.Select(o => new OptionsInfo()
                    {
                        OptionIds = o.OptionId,
                        Text = o.OptionText
                    }).ToList()
                })
            });
        }

        var QuestionGroups = _recruitmentManager.GetQuestionGroupsByRecruitmentId(recruitment.RecruitmentId);
        return View(new RecruitmentViewModel()
        {
            RecruitmentId = recruitment.RecruitmentId,
            Gemeente = recruitment.Gemeente,
            SizeOfRecruitment = recruitment.SizeOfRecruitment,
            DefaultQuestionGroups = QuestionGroups.Select(dq => new QuestionGroupInfo()
            {
                QuestionGroupId = dq.QuestionGroupId,
                QuestionGroupName = dq.Name,
                QuestionGroupPercentage = dq.Percentage
            }),
            DefaultQuestions = defaultQuestions.Questions.Select(dq => new QuestionInfo()
            {
                QuestionId = dq.QuestionId,
                QuestionText = dq.QuestionText,
                OptionIds = dq.Options.Select(o => new OptionsInfo()
                {
                    OptionIds = o.OptionId,
                    Text = o.OptionText
                }).ToList()
            }),
            ExtraQuestions = recruitment.ExtraQuestions?.Questions.Select(dq => new QuestionInfo()
            {
                QuestionId = dq.QuestionId,
                QuestionText = dq.QuestionText,
                OptionIds = dq.Options.Select(o => new OptionsInfo()
                {
                    OptionIds = o.OptionId,
                    Text = o.OptionText
                }).ToList()
            }),
        });
    }

    [Route("Loting/{recruitmentId}")]
    [Authorize(Roles = "Organisatie")]
    public ViewResult Loting(Guid recruitmentId)
    {
        var recruitment = _recruitmentManager.GetByIdAsync(recruitmentId).Result;
        return View(recruitment);
    }

    [Route("RecruitmentOverZicht")]
    [Authorize(Roles = "Organisatie,Admin")]
    public ViewResult RecruitmentOverZicht()
    {
        var user = _userManager.GetUserAsync(User).Result;
        if (user == null)
        {
            return View(new List<Recruitment>());
        }

        var organization = _organizationManager.GetOrganizationFromUser(user);
        if (organization == null) return View(new List<Recruitment>());

        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);

        List<Recruitment> recruitments = new List<Recruitment>();

        foreach (var panel in panels)
        {
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panel.PanelId);

                if (recruitment != null)
                    recruitments.Add(recruitment);
            }
        }

        return View(recruitments);
    }

    [Route("Codes")]
    [Authorize(Roles = "Organisatie")]
    public ViewResult Codes()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var organization = _organizationManager.GetOrganizationFromUser(user);
        if (organization == null) return View(new List<Recruitment>());

        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);

        List<Recruitment> recruitments = new List<Recruitment>();

        foreach (var panel in panels)
        {
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panel.PanelId);

                if (recruitment != null)
                    recruitments.Add(recruitment);
            }
        }

        return View(recruitments);
    }

    [Route("Mails/{recruitmentId}")]
    public ViewResult Mails(Guid recruitmentId)
    {
        return View(new EmailViewModel()
        {
            RecruitmentId = recruitmentId,
            Subject = $"You have been selected too participate in the panel about ...",
            Body =
                "Congratulations, you will get more details in 1 - 2 weeks. If you are not available, please contact the organisator of this panel."
        });
    }


    [Route("Verslagen")]
    [Authorize(Roles = "Organisatie,Admin")]
    public async Task<ViewResult> Verslagen()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return View(new List<Document>());
        }

        var documenten = await _organizationManager.GetDocumentsForTenant(user.TenantId);
        ViewBag.Panels = await _panelManager.GetPanelsForTenantAsync(user.TenantId);

        return View(documenten);
    }

    [Route("Dashboard")]
    [Authorize(Roles = "Organisatie")]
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
    [Authorize(Roles = "Organisatie")]
    public RedirectToActionResult SendMail(EmailViewModel emailViewModel)
    {
        var recruitment = _recruitmentManager.GetRecruitmentWithPanelAndParticipants(emailViewModel.RecruitmentId);
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if (user == null || recruitment.Panel == null || !recruitment.Panel.TenantId.Equals(user.TenantId))
        {
            return RedirectToAction("Index", "Home");
        }

        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment, emailViewModel.Subject, emailViewModel.Body);

        return RedirectToAction("Mails", new { recruitmentId = emailViewModel.RecruitmentId });
    }
}