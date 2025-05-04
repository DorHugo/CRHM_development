using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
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
    private readonly IQuestionManager _questionManager;
    private readonly DocumentProcessor _DocumentProcessor;
    private readonly IManager<QuestionGroup> _questionGroupManager;


    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager, IPanelManager panelManager, IFacilitationManager facilitationManager, UserManager userManger, IQuestionManager questionManager, DocumentProcessor documentProcessor)

    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager, IPanelManager panelManager, IFacilitationManager facilitationManager, UserManager userManger, IQuestionManager questionManager, IManager<QuestionGroup> questionGroupManager)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
        _userManger = userManger;
        _questionManager = questionManager;
        _DocumentProcessor = documentProcessor;
        _questionGroupManager = questionGroupManager;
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
        var defaultQuestions = _questionManager.GetDefaultQuestions();
        
        if (recruitment == null)
        {
            var newRecruitment = new Recruitment()
            {
                Panel = _panelManager.GetByIdAsync(panelId).Result
            };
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
            {QuestionId = dq.QuestionId,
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
    public ViewResult Loting(Guid recruitmentId)
    {
        var recruitment = _recruitmentManager.GetByIdAsync(recruitmentId).Result;
        return View(recruitment);
    }

    [Route("RecruitmentOverZicht")]
    public ViewResult RecruitmentOverZicht()
    {
        var user = _userManger.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);
        
        List<Recruitment> recruitments = new List<Recruitment>();
        
        foreach (var panel in panels)
        {
            var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panel.PanelId);
            
            if(recruitment != null)
             recruitments.Add(recruitment);
        }
            return View(recruitments);
    }

    [Route("Codes")]
    public ViewResult Codes()
    {
        var user = _userManger.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId);
        
        List<Recruitment> recruitments = new List<Recruitment>();
        
        foreach (var panel in panels)
        {
            var recruitment = _recruitmentManager.GetRecruitmentFromPanelId(panel.PanelId);
            
            if(recruitment != null)
                recruitments.Add(recruitment);
        }
        return View(recruitments);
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
        var panels = _panelManager.GetPanelsFromOrganizationId(organization.OrganizationId).SingleOrDefault(c => c.Topic=="Mobiliteit");
        var projectPagina = _panelManager.GetProjectPaginaDocumentFromPanelId(panels.PanelId);

        if (projectPagina is null)
        {
            var document = new Document
            {
                DocumentId = Guid.NewGuid(),
                Title = "ProjectPagina",
                PanelId = panels.PanelId,
                Data = Encoding.UTF8.GetBytes($"\n"),
                CreatedAt = DateTime.UtcNow,
                FileType = ".txt",
                Visibility = Visibility.Prive
            };
            
            _organizationManager.AddDocumentToPanel(document, panels);

            var documents = _panelManager.GetDocumentsFromPanel(panels.PanelId);
            
            return View(new ProjectPaginaViewModel
            {
                PanelId = panels.PanelId,
                Documents = documents.Select(d => new DocumentViewModel
                {
                    Title = d.Title,
                    Content = _DocumentProcessor.ProcessDocument(d.Data,d.FileType,false).GetAwaiter().GetResult()
                })
            });
        }
        
        var content = _DocumentProcessor.ProcessDocument(projectPagina.Data,projectPagina.FileType,false).GetAwaiter().GetResult();
        var lines = content.Split('\n');
        var title = lines[0];
        var description = string.Join('\n', lines.Skip(1)); 
        var documentss = _panelManager.GetDocumentsFromPanel(panels.PanelId);

        return View(new ProjectPaginaViewModel
        {
            PanelId = panels.PanelId,
            Title = title,
            Description = description,
            Documents = documentss.Select(d => new DocumentViewModel
            {
                Title = d.Title,
                Content = _DocumentProcessor.ProcessDocument(d.Data, d.FileType,false).GetAwaiter().GetResult()
            })        
        });
    }
    
    
    [Route("SendMail")]
    public RedirectToActionResult SendMail(EmailViewModel emailViewModel)
    {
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