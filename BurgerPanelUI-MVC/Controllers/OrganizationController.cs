using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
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
    private readonly DocumentProcessor _documentProcessor;
    private readonly IManager<QuestionGroup> _questionGroupManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly UserManager _userManager;

    
    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager, DocumentProcessor documentProcessor,
        IPanelManager panelManager, IFacilitationManager facilitationManager, UserManager userManager,
        IQuestionManager questionManager, IQuestionGroupManager questionGroupManager)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
        _userManager = userManager;
        _questionManager = questionManager;
        _documentProcessor = documentProcessor;
        _questionGroupManager = questionGroupManager;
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
        var panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);

        List<PanelRecruitmentsModel> panelRecruitments = new List<PanelRecruitmentsModel>();

        foreach (var panel in panels)
        {
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panel.PanelId);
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
    public async Task<ViewResult> Rekruting(Guid panelId)
    {
        var panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult();
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();

        if (user == null || !panel.TenantId.Equals(user.TenantId))
        {
            return View(new RecruitmentViewModel());
        }

        var recruitment = _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panelId);
        var defaultQuestions = _questionManager.GetDefaultQuestions();

        if (recruitment == null)
        {
            var newRecruitment = await _recruitmentManager.AddAsync(r => { r.Panel = panel; });

            var extraQuestionGroup = new QuestionGroup
            {
                RecruitmentId = newRecruitment.RecruitmentId,
                Name = "Extra Questions",
                isLotingGroup = false,
                isExtraQuestions = true
            };

            newRecruitment.ExtraQuestions = extraQuestionGroup;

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

        var panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);

        List<Recruitment> recruitments = new List<Recruitment>();

        foreach (var panel in panels)
        {
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panel.PanelId);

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

        var panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);

        List<Recruitment> recruitments = new List<Recruitment>();

        foreach (var panel in panels)
        {
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panel.PanelId);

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
        var documenten = _organizationManager.GetAllDocumentsFromPanel();
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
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
        var totalAdviezen = await _organizationManager.GetAmountOfDocuments();
        var actievePanels = await _panelManager.GetAmountOfPanels();
        var laatsteFacilitation = await _facilitationManager.GetAllAsync().LastAsync();

        var model = new DashboardViewModel
        {
            ActievePanels = actievePanels,
            LaatsteFacilitation = laatsteFacilitation,
        };
        return View(model);
    }


    [Route("Enquete")]
    public ViewResult Enquete()
    {
        var user = _userManger.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId).First(p => p.Topic == "Mobiliteit");
        var enquete = _panelManager.GetEnqueteFromPanelId(panels.PanelId);

        if (enquete is null)
        {
            var Enquete = new Enquete
            {
                Published = false
            };
            panels.Enquete = Enquete; 
            _panelManager.ChangeAsync(panels);
            _panelManager.AddEnquete(Enquete);
        }
        return View(panels.Enquete);
    }
    
    
    [Route("MyPanels")]
    public ViewResult MyPanels()
    {
        var user = _userManger.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);
        return View(panels);
    }
    
    [Route("PublishEnquete/{EnqueteId}")]
    public RedirectToActionResult PublishEnquete(Guid EnqueteId)
    {
        var enquete = _panelManager.GetEnqueteById(EnqueteId);
        enquete.Published = true;
        _panelManager.ChangeEnquete(enquete);

        var panel = _panelManager.GetPanelFromEnquete(enquete.EnqueteId);
        
        _panelManager.SendMailsTooPanelParticipants(panel,"Lol",_userManger.GetUrlForView("PanelLid/Enquete"));
        
        return RedirectToAction("Enquete");
    }
    

    [Route("ProjectPagina")]
    public ViewResult ProjectPagina()
    {
        var user = _userManger.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panel = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId).SingleOrDefault(c => c.Topic=="Mobiliteit");
        var projectPagina = _panelManager.GetProjectPaginaDocumentFromPanelId(panel.PanelId);

        if (projectPagina is null)
        {
            var document = new Document
            {
                DocumentId = Guid.NewGuid(),
                Title = "ProjectPagina",
                PanelId = panel.PanelId,
                Data = Encoding.UTF8.GetBytes($"\n"),
                CreatedAt = DateTime.UtcNow,
                FileType = ".txt",
                Visibility = Visibility.Prive
            };
            
            _organizationManager.AddDocumentToPanel(document, panel);

            var documents = _panelManager.GetDocumentsFromPanel(panel.PanelId);
            
            return View(new ProjectPaginaViewModel
            {
                PanelId = panel.PanelId,
                Documents = documents.Select(d => new DocumentViewModel
                {
                    Title = d.Title,
                    Content = _documentProcessor.ProcessDocument(d.Data,d.FileType,false).GetAwaiter().GetResult()
                })
            });
        }
        
        var content = _documentProcessor.ProcessDocument(projectPagina.Data,projectPagina.FileType,false).GetAwaiter().GetResult();
        var lines = content.Split('\n');
        var title = lines[0];
        var description = string.Join('\n', lines.Skip(1)); 
        var documentss = _panelManager.GetDocumentsFromPanel(panel.PanelId);

        return View(new ProjectPaginaViewModel
        {
            PanelId = panel.PanelId,
            Title = title,
            Description = description,
            Documents = documentss.Select(d => new DocumentViewModel
            {
                Title = d.Title,
                Content = _documentProcessor.ProcessDocument(d.Data, d.FileType,false).GetAwaiter().GetResult()
            })        
        });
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

        var recruitment = _recruitmentManager.GetRecruitmentWithPanelAndParticipants((Guid)emailViewModel.RecruitmentId);
        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment, emailViewModel.Subject,emailViewModel.Body);
        
        return RedirectToAction("Mails", new { recruitmentId = emailViewModel.RecruitmentId });
    }
    [Route("Mails/{RecruitmentId}")]
    public ViewResult Mails(Guid RecruitmentId)
    {
        return View(new EmailViewModel()
        {
            RecruitmentId = RecruitmentId,
        });
    }


}