using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
public class OrganizationController : Controller
{
    private readonly IEmailSender _emailSender;
    private readonly IFacilitationManager _facilitationManager;
    private readonly ILogger _logger;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly IQuestionManager _questionManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly RoleManager<Roles> _roleManager;
    private readonly UserManager _userManager;

    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager,
        IPanelManager panelManager, UserManager userManager,
        IQuestionManager questionManager, IQuestionGroupManager questionGroupManager, RoleManager<Roles> roleManager,
        LoggerFactory loggerFactory, IEmailSender emailSender, IFacilitationManager facilitationManager)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _userManager = userManager;
        _questionManager = questionManager;
        _questionGroupManager = questionGroupManager;
        _roleManager = roleManager;
        _emailSender = emailSender;
        _facilitationManager = facilitationManager;
        _questionGroupManager = questionGroupManager;
        _logger = new Logger<OrganizationController>(loggerFactory);
    }

    #region Organization user management

    [HttpPost("CreateOrganizationUser")]
    [Authorize(Roles = "Organisatie")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrganizationUser(NewUserModel newUserModel)
    {
        if (ModelState.IsValid)
        {
            var organization = await _organizationManager.GetOrganizationFromUser(
                await _userManager.GetUserAsync(User) ?? throw new InvalidOperationException());

            if (organization == null)
                return BadRequest();

            var newUser = new UserClass(newUserModel.FirstName + " " + newUserModel.LastName, Guid.NewGuid().ToString(),
                Role.Organisatie, true, newUserModel.Email, string.Empty,
                await _roleManager.FindByNameAsync("Organisatie") ?? new OrganisatieRole());
            newUser.UserName = (newUser.UserName ?? string.Empty).Replace(" ", "");
            newUser.TenantId = organization.TenantId;
            newUser.EmailConfirmed = true;
            var organizationUser = new OrganizationUser(organization, newUser);
            organizationUser.TenantId = organization.TenantId;
            newUser.Organization = organizationUser;
            organization.OrganizationUsers.Add(organizationUser);
            await _userManager.CreateAsync(newUser, newUserModel.Password);
            await _userManager.AddToRoleAsync(newUser, "Organisatie");
            if (!newUser.TenantId.Equals(organization.TenantId))
            {
                newUser.TenantId = organization.TenantId;
            }
            await _organizationManager.ChangeAsync(organization);
            TempData["SuccessMessage"] = "User created successfully!";
            return RedirectToAction("MyOrganization");
        }

        TempData["ErrorMessage"] = "Please correct the errors in the form";
        return RedirectToAction("MyOrganization");
    }

    #endregion


    [Route("Rekruting")]
    [Authorize(Roles = "Organisatie")]
    public async Task<ViewResult> Rekruting(Guid panelId)
    {
        var panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult();
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();

        if (panel != null && (user == null || !panel.TenantId.Equals(user.TenantId)))
            return View(new RecruitmentViewModel());

        var recruitment = await _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panelId);
        var defaultQuestions = await _questionManager.GetDefaultQuestions();

        if (recruitment == null)
        {
            var newRecruitment = await _recruitmentManager.AddAsync(r => { r.Panel = panel; });

            var extraQuestionGroup = await _questionGroupManager.AddAsync(r =>
            {
                r.RecruitmentId = newRecruitment.RecruitmentId;
                r.Name = "Extra Questions";
                r.isLotingGroup = false;
                r.isExtraQuestions = true;
                r.TenantId = user!.TenantId;
            });

            newRecruitment.ExtraQuestions = extraQuestionGroup;
            recruitment = newRecruitment;
            
            await _recruitmentManager.ChangeAsync(recruitment);
        }

        var questionGroups = await _recruitmentManager.GetQuestionGroupsByRecruitmentId(recruitment.RecruitmentId);
        return View(new RecruitmentViewModel
        {
            RecruitmentId = recruitment.RecruitmentId,
            Gemeente = recruitment.Gemeente,
            SizeOfRecruitment = recruitment.SizeOfRecruitment,
            DefaultQuestionGroups = questionGroups.Select(dq => new QuestionGroupInfo
            {
                QuestionGroupId = dq.QuestionGroupId,
                QuestionGroupName = dq.Name,
                QuestionGroupPercentage = dq.Percentage
            }),
            DefaultQuestions = defaultQuestions?.Questions.Select(dq => new QuestionDto
            {
                QuestionId = dq.QuestionId,
                QuestionText = dq.QuestionText,
                OptionIds = dq.Options.Select(o => new OptionsDto
                {
                    OptionIds = o.OptionId,
                    Text = o.OptionText
                }).ToList()
            }),
            ExtraQuestions = recruitment.ExtraQuestions?.Questions.Select(dq => new QuestionDto
            {
                QuestionId = dq.QuestionId,
                QuestionText = dq.QuestionText,
                OptionIds = dq.Options.Select(o => new OptionsDto
                {
                    OptionIds = o.OptionId,
                    Text = o.OptionText
                }).ToList()
            }),
            HasCodes = recruitment.DefaultQuestionsGroups.Any(q => q.Codes.Any()),
            PanelId = recruitment.Panel?.PanelId.ToString()
        });
    }

    [Route("Loting")]
    [Authorize(Roles = "Organisatie")]
    public async Task<ViewResult> Loting(Guid panelId)
    {
        var recruitment =
            await _recruitmentManager.GetRecruitmentWithQuestionGroupsFromPanelId(panelId);
        if (recruitment == null)
        {
            return View(new LotingViewModel());
        }

        var questionStats = new List<QuestionStatsDto>();
        if (recruitment != null && recruitment.ExtraQuestions != null)
            foreach (var question in recruitment.ExtraQuestions.Questions)
            {
                var questionStat = new QuestionStatsDto
                {
                    QuestionText = question.QuestionText,
                    QuestionId = question.QuestionId
                };
                foreach (var option in question.Options)
                {
                    var optionStat = new OptionStatsDto
                    {
                        OptionText = option.OptionText,
                        AmountChosen = await _questionManager.GetAmountOptionChosenFromOptionId(option.OptionId)
                    };
                    questionStat.Options.Add(optionStat);
                }

                questionStats.Add(questionStat);
            }

        return View(new LotingViewModel
        {
            Recruitment = recruitment,
            QuestionStats = questionStats
        });
    }


    [Route("Codes")]
    [Authorize(Roles = "Organisatie")]
    public ViewResult Codes(Guid panelId)
    {
        var recruitment = _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panelId).GetAwaiter().GetResult();
        return View(recruitment);
    }

    [Route("Verslagen")]
    [Authorize(Roles = "Organisatie,Admin")]
    public async Task<ViewResult> Verslagen(Guid panelId)
    {
        var documenten = await _organizationManager.GetDocumentsForPanel(panelId);
        ViewBag.Panel = await _panelManager.GetByIdAsync(panelId);

        return View(documenten);
    }

    [Route("Dashboard")]
    [Authorize(Roles = "Organisatie")]
    public IActionResult Dashboard(Guid panelId)
    {
        Response.Cookies.Append("SelectedPanel", panelId.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            IsEssential = true,
            Path = "/"
        });

        var panelWithPhasesAndTasks = _panelManager.GetPanelWithPhasesAndTasks(panelId).GetAwaiter().GetResult();
        var currentPhase = panelWithPhasesAndTasks?.GetCurrentPhase() ?? throw new Exception("No panel found");

        switch (currentPhase.Phase.PhaseType)
        {
            case PhaseType.Rekrutering:
                var recruitment = _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panelId).GetAwaiter()
                    .GetResult();
                if (recruitment != null)
                    currentPhase.UpdateRekrutingToDoItems(recruitment);
                break;
            case PhaseType.InformatieProject:
                var timelineCount = _panelManager.GetTimeLineFromPanelId(panelId).GetAwaiter().GetResult().Count();
                var verslagCount = _organizationManager.GetDocumentsForPanel(panelId).GetAwaiter().GetResult().Count();
                var announcementsCount = _organizationManager.GetAnnouncementsFromPanel(panelId).GetAwaiter()
                    .GetResult().Count();
                currentPhase.UpdateInforamtionProjectToDoItems(announcementsCount > 0, verslagCount > 0,
                    timelineCount > 0);
                break;
            case PhaseType.Faciliteren:
                var facilitations = _facilitationManager.GetFacilitationsFromPanelId(panelId).GetAwaiter().GetResult()
                    .Count();
                var votes = _panelManager.GetRecommendationsForPanel(panelId).GetAwaiter().GetResult();

                currentPhase.UpdateFaciliterenToDoItems(facilitations > 0, votes.Count(v => v.IsFinished) > 0,
                    votes.Count(v => v.IsFinished && !v.Decision.IsNullOrEmpty()) > 0);
                break;
            case PhaseType.Reflecteren:
                var enquete = _panelManager.GetEnqueteFromPanelId(panelId);
                if (enquete == null)
                    currentPhase.UpdateReflecterenToDoItems(false, false, false);
                else
                    currentPhase.UpdateReflecterenToDoItems(true, enquete.Questions.Any(), enquete.Published);

                break;
        }

        _panelManager.ChangePanelPhase(currentPhase);

        return View(new DashboardViewModel
        {
            Panel = panelWithPhasesAndTasks,
            CurrentPhase = currentPhase,
            PhaseToDoItems = currentPhase.PhaseToDoItems
        });
    }


    [Route("Enquete")]
    [Route("Enquete/{panelId}")]
    public ViewResult Enquete(Guid panelId)
    {
        var panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult();
        var enquete = _panelManager.GetEnqueteFromPanelId(panelId);

        if (panel is null)
        {
            return View();
        }

        if (enquete is null)
        {
            enquete = _panelManager
                .AddEnqueteAsync(false, new List<Question>(), DateOnly.FromDateTime(DateTime.Now), null, panel)
                .GetAwaiter().GetResult();
        }

        var questionStats = new List<QuestionStatsDto>();
        var totaalIngevuld = 0;
        if (enquete.Published)
        {
            questionStats = new List<QuestionStatsDto>();

            enquete.Questions.ForEach(async void (q) =>
            {
                totaalIngevuld = 0;
                var questionStat = new QuestionStatsDto
                {
                    QuestionText = q.QuestionText,
                    QuestionId = q.QuestionId
                };
                foreach (var o in q.Options)
                {
                    var option = new OptionStatsDto
                    {
                        OptionText = o.OptionText,
                        AmountChosen = await _questionManager.GetAmountOptionChosenFromOptionId(o.OptionId)
                    };
                    totaalIngevuld += option.AmountChosen;
                    questionStat.Options.Add(option);
                    questionStat.TotalAnswers += option.AmountChosen;
                }

                questionStats.Add(questionStat);
            });
        }

        var panelParticipants = _panelManager.GetPanelParticipantsFromPanelId(panelId);


        return View(new EnqueteViewModel
        {
            EnqueteId = enquete.EnqueteId.ToString(),
            Published = enquete.Published,
            AantalIngevulde = totaalIngevuld,
            AntalDoorgestuurt = panelParticipants.Count(),
            EndDate = enquete.EndDate ?? enquete.StartDate,
            StartDate = enquete.StartDate,
            Questions = enquete.Questions,
            QuestionStats = questionStats
        });
    }


    [Route("MyPanels")]
    public ViewResult MyPanels()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if (user == null) return View();

        var organization = _organizationManager.GetOrganizationFromUser(user).GetAwaiter().GetResult();

        if (organization is null)
            return View();

        var panels = _panelManager.GetPanelsFromOrganizationWithPanelPhases(organization.OrganizationId).GetAwaiter()
            .GetResult();

        return View(panels);
    }

    [Route("MyOrganization")]
    public ViewResult MyOrganization()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if (user == null) return View();

        var organization = _organizationManager.GetOrganizationFromUser(user).GetAwaiter().GetResult();

        if (organization is null)
            return View();

        var organizationAll = _organizationManager
            .GetOrganizationWithEverythingFromOrganizationId(organization.OrganizationId).GetAwaiter().GetResult();

        return View(new UserManagementViewModel
        {
            Organization = organizationAll
        });
    }

    [Route("PublishEnquete/{enqueteId}")]
    public async Task<RedirectToActionResult> PublishEnquete(Guid enqueteId,[Bind("StartDate,EndDate")] EnqueteViewModel viewModel)
    {
        var enquete = await _panelManager.GetEnqueteById(enqueteId);
        
        if (enquete is null)
            return RedirectToAction("Enquete", new { id = Guid.Empty });
        
        var panel = await _panelManager.GetPanelFromEnquete(enquete.EnqueteId);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Panel could not be found");
            TempData["ErrorMessage"] = "The given panel could not be published. Please try again later.";
            return RedirectToAction("Enquete", new { id = panel.PanelId });
            
        }
        var startUtc = viewModel.StartDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var endUtc = viewModel.EndDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        
        enquete.Published = true;
        enquete.EndDate = DateOnly.FromDateTime(endUtc);;
        enquete.StartDate = DateOnly.FromDateTime(startUtc);
        _panelManager.ChangeEnquete(enquete);


        if (panel == null)
        {
            _logger.LogWarning("Panel could not be found");
            TempData["ErrorMessage"] = "The given panel could not be found. Please try again later.";
            return RedirectToAction("Enquete", new { id = Guid.Empty });
        }

        _panelManager.SendMailsTooPanelParticipantsAsync(panel, "Nieuwe enquête gepubliceerd – uw mening telt!",
            $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"" />
  <title>Nieuwe Enquête</title>
  <style>
    /* Algemene bovenliggende stijlen */
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f4;
      font-family: Arial, sans-serif;
      color: #333333;
    }}
    .email-container {{
      max-width: 600px;
      margin: 40px auto;
      background-color: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    /* Header-stijl */
    .email-header {{
      background-color: #005b96;
      padding: 20px;
      text-align: center;
    }}
    .email-header h1 {{
      margin: 0;
      font-size: 24px;
      color: #ffffff;
      font-weight: normal;
    }}
    /* Body-stijl */
    .email-body {{
      padding: 20px 30px;
      line-height: 1.6;
    }}
    .email-body p {{
      margin: 0 0 16px;
    }}
    /* Button-stijl */
    .cta-button {{
      display: inline-block;
      margin: 20px 0;
      padding: 12px 24px;
      background-color: #007acc;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 4px;
      font-size: 16px;
      font-weight: bold;
    }}
    .cta-button:hover {{
      background-color: #005b96;
    }}
    /* Footer-stijl */
    .email-footer {{
      background-color: #f0f0f0;
      padding: 15px 30px;
      font-size: 14px;
      color: #777777;
    }}
    .email-footer p {{
      margin: 0;
    }}
  </style>
</head>

<body>
  <div class=""email-container"">
    <!-- Header -->
    <div class=""email-header"">
      <h1>Uitnodiging voor deelname aan enquête</h1>
    </div>

    <!-- Body -->
    <div class=""email-body"">
      <p>Geachte <strong>[Naam]</strong>,</p>

      <p>
        Met veel plezier informeren wij u dat er een nieuwe enquête is gepubliceerd op ons panelplatform. 
        Als gewaardeerd panellid nodigen wij u graag uit om deel te nemen en uw mening te delen over dit belangrijke onderwerp.
      </p>

      <p>
        <strong>Beschikbaar van:</strong> <span style=""color: #005b96;"">{viewModel.StartDate.ToShortDateString()}</span><br />
        <strong>Beschikbaar tot:</strong> <span style=""color: #005b96;"">{viewModel.EndDate.ToShortDateString()}</span>
      </p>

      <p>
        Klik op de knop hieronder om direct naar de enquête te gaan:
      </p>

      <a 
        href=""{_userManager.GetUrlForView("PanelLid/Enquete")}"" 
        class=""cta-button""
        target=""_blank""
        rel=""noopener""
      >
        Naar de enquête
      </a>

      <p>
        Uw bijdrage is van groot belang en helpt ons waardevolle inzichten te verzamelen. 
        Het invullen van de enquête neemt slechts enkele minuten van uw tijd in beslag.
      </p>

      <p>
        Wij danken u bij voorbaat voor uw medewerking.
      </p>

      <p>
        Met vriendelijke groet,<br />
        Het Panelteam<br />
        <em>[Naam organisatie]</em>
      </p>
    </div>

    <!-- Footer -->
    <div class=""email-footer"">
      <p>
        U ontvangt deze e-mail omdat u bent ingeschreven als lid van ons panelplatform. 
        Voor vragen kunt u contact opnemen via <a href=""mailto:info@organisatie.nl"">info@organisatie.nl</a>.
      </p>
    </div>
  </div>
</body>
</html>
");

        return RedirectToAction("Enquete", new { id = panel.PanelId });
    }

    [Route("ProjectPagina")]
    public async Task<ViewResult> ProjectPagina(Guid panelId)
    {
        var panel = await _panelManager.GetPanelForProjectPagina(panelId);
        return View(panel);
    }


    [Route("SendMail")]
    [Authorize(Roles = "Organisatie")]
    public RedirectToActionResult SendMail(EmailViewModel emailViewModel)
    {
        var recruitment = _recruitmentManager.GetRecruitmentWithPanelAndParticipants(emailViewModel.RecruitmentId)
            .GetAwaiter().GetResult();
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if (user == null || recruitment == null || recruitment.Panel == null ||
            !recruitment.Panel.TenantId.Equals(user.TenantId))
        {
            TempData["ErrorMessage"] =
                "Mail could not be sent because you do not have the correct authorization. Please try again with another account.";
            return RedirectToAction("Index", "Home");
        }

        if (emailViewModel.Subject is null || emailViewModel.Body is null)
            return RedirectToAction("Index", "Home");

        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment, emailViewModel.Subject, emailViewModel.Body);

        return RedirectToAction("Mails", new { recruitmentId = emailViewModel.RecruitmentId });
    }

    [HttpPost("SaveQuestionaireResult")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> SaveQuestionaireResult(QuestionnaireViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            // If model validation fails, return to the form with existing data
            var questions = await _organizationManager.GetOrganizationQuestionsWithOptions();
            return RedirectToAction("Questionnaire", "Home", questions.ToList());
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var organization = await _organizationManager.GetOrganizationFromUser(user);
        if (organization == null) return Unauthorized();

        var succeeded =
            await _organizationManager.ClearOrganizationAnswerQuestionsFromOrganizationAsync(
                organization.OrganizationId);

        if (!succeeded) return BadRequest();

        var listOfTasks = new List<Task>();

        foreach (var answer in viewModel.Questions)
            listOfTasks.Add(_organizationManager.AddOrganizationAnswerQuestionAsync(organization.OrganizationId,
                answer.QuestionId,
                answer.SelectedOptionId));

        await Task.WhenAll(listOfTasks);

        return RedirectToAction("Results", new { organizationId = organization.OrganizationId });
    }


    [Route("Results")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> Results(Guid organizationId)
    {
        var organization = await _organizationManager.GetOrganizationClassByIdWithAnswerQuestions(organizationId);

        if (organization == null) return NotFound();

        var totalScore = (int)organization.QuestionsAndAnswers
            .Where(a => a.Option != null)
            .Sum(a => a.Option!.Weight)!;

        string recommendation;
        string recommendationClass;

        if (totalScore <= 13)
        {
            recommendation = "Een burgerpanel is minder geschikt";
            recommendationClass = "danger";
        }
        else if (totalScore <= 19)
        {
            recommendation = "Een burgerpanel kan mits een aantal knelpunten";
            recommendationClass = "warning";
        }
        else
        {
            recommendation = "Een burgerpanel is zeer geschikt";
            recommendationClass = "success";
        }

        var viewModel = new ResultsViewModel
        {
            TotalScore = totalScore,
            Recommendation = recommendation,
            RecommendationClass = recommendationClass,
            AnsweredQuestions = organization.QuestionsAndAnswers
                .Where(a => a.Option != null)
                .Select(a => new AnsweredQuestionViewModel
                {
                    QuestionText = a.Question.QuestionText,
                    SelectedOptionText = a.Option!.OptionText,
                    Weight = (int)a.Option.Weight!
                })
                .ToList()
        };
        TempData["SuccesMessage"] = "Your answer was successfully saved.";
        return View(viewModel);
    }

    [Route("TimeLine")]
    public IActionResult TimeLine(Guid panelId)
    {
        var timeLine = _panelManager.GetTimeLineFromPanelId(panelId).GetAwaiter().GetResult();
        return View(timeLine);
    }

    [Route("Announcements")]
    public ViewResult Announcements(Guid panelId)
    {
        var annoucements = _organizationManager.GetAnnouncementsFromPanel(panelId).GetAwaiter().GetResult();
        return View(annoucements);
    }

    [Route("Mails/{recruitmentId}")]
    public ViewResult Mails(Guid recruitmentId)
    {
        return View(new EmailViewModel
        {
            RecruitmentId = recruitmentId
        });
    }

    #region Admin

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
        await _userManager.UpdateAsync(organization.ContactPersoon);
        await _emailSender.SendEmailAsync(organization.ContactPersoon.Email ?? throw new InvalidOperationException(),
            "Your Organization account has been approved", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"" />
  <title>Account Goedgekeurd</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f4;
      font-family: Arial, sans-serif;
      color: #333333;
    }}
    .email-container {{
      max-width: 600px;
      margin: 40px auto;
      background-color: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .email-header {{
      background-color: #005b96;
      padding: 20px;
      text-align: center;
    }}
    .email-header h1 {{
      margin: 0;
      font-size: 24px;
      color: #ffffff;
      font-weight: normal;
    }}
    .email-body {{
      padding: 20px 30px;
      line-height: 1.6;
    }}
    .email-body p {{
      margin: 0 0 16px;
    }}
    .cta-button {{
      display: inline-block;
      margin: 20px 0;
      padding: 12px 24px;
      background-color: #007acc;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 4px;
      font-size: 16px;
      font-weight: bold;
    }}
    .cta-button:hover {{
      background-color: #005b96;
    }}
    .email-footer {{
      background-color: #f0f0f0;
      padding: 15px 30px;
      font-size: 14px;
      color: #777777;
    }}
    .email-footer p {{
      margin: 0;
    }}
  </style>
</head>

<body>
  <div class=""email-container"">
    <!-- Header -->
    <div class=""email-header"">
      <h1>Uw account is goedgekeurd</h1>
    </div>

    <!-- Body -->
    <div class=""email-body"">
      <p>Geachte <strong>[Organisatienaam]</strong>,</p>

      <p>
        Met veel genoegen informeren wij u dat uw account bij <strong>[Naam organisatie]</strong> is goedgekeurd. 
        U kunt nu inloggen op onze website en gebruikmaken van alle beschikbare functionaliteiten.
      </p>

      <p>
        <strong>Inloggegevens:</strong><br/>
        Gebruikersnaam: <em>[Uw gebruikersnaam]</em><br/>
        E-mailadres: <em>[Uw e-mailadres]</em>
      </p>

      <p>
        Klik op de knop hieronder om direct naar de inlogpagina te gaan:
      </p>

      <a 
        href=""{_userManager.GetUrlForView("Account / Login")}"" 
        class=""cta-button""
        target=""_blank""
        rel=""noopener""
      >
        Inloggen op uw account
      </a>

      <p>
        Na het inloggen kunt u uw profiel bekijken, instellingen aanpassen en direct aan de slag met onze diensten.
      </p>

      <p>
        Mocht u vragen hebben of ondersteuning nodig hebben, neem dan gerust contact op met onze klantenservice.
      </p>

      <p>
        Met vriendelijke groet,<br />
        Het Supportteam<br />
        <em>[Naam organisatie]</em>
      </p>
    </div>

    <!-- Footer -->
    <div class=""email-footer"">
      <p>
        U ontvangt deze e-mail omdat u zich heeft geregistreerd bij <strong>[Naam organisatie]</strong>. 
        Voor vragen kunt u contact opnemen via <a href=""mailto:info@organisatie.nl"">info@organisatie.nl</a>.
      </p>
    </div>
  </div>
</body>
</html>
");
        return RedirectToAction(nameof(Pending));
    }

    [HttpGet("ManageAdmins")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ManageAdmins()
    {
        var adminRole = await _roleManager.FindByNameAsync("Admin");
        if (adminRole == null)
        {
            await _roleManager.CreateAsync(new AdminRole());
            _logger.LogCritical("Admin role does not exist. Creating admin role");
        }

        var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
        var viewModel = new AdminManagementViewModel
        {
            AdminUsers = adminUsers,
            NewAdminModel = new CreateAdminViewModel()
        };

        return View(viewModel);
    }

    [HttpPost("CreateAdmin")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAdmin([Bind(Prefix = "NewAdminModel")] CreateAdminViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new UserClass
            {
                UserName = model.Email,
                Email = model.Email,
                TenantId = "Default",
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["SuccessMessage"] = $"Admin user {model.Email} created successfully.";
                await _emailSender.SendEmailAsync(user.Email, @"An Admin user has been created with your Email!",
                    $"<!DOCTYPE html>\n<html lang=\"nl\">\n<head>\n  <meta charset=\"UTF-8\">\n  <title>Adminaccount Aangemaakt</title>\n  <style>\n    body {{\n      font-family: Arial, sans-serif;\n      background-color: #f4f4f4;\n      padding: 20px;\n      color: #333;\n    }}\n    .email-container {{\n      max-width: 600px;\n      margin: auto;\n      background-color: #ffffff;\n      padding: 30px;\n      border-radius: 8px;\n      box-shadow: 0 2px 6px rgba(0,0,0,0.1);\n    }}\n    .header {{\n      font-size: 20px;\n      font-weight: bold;\n      margin-bottom: 20px;\n    }}\n    details {{\n      margin-top: 20px;\n      background-color: #f9f9f9;\n      padding: 10px;\n      border: 1px solid #ccc;\n      border-radius: 6px;\n    }}\n    summary {{\n      cursor: pointer;\n      font-weight: bold;\n      color: #0066cc;\n    }}\n    .footer {{\n      margin-top: 30px;\n      font-size: 12px;\n      color: #888;\n    }}\n  </style>\n</head>\n<body>\n  <div class=\"email-container\">\n    <div class=\"header\">Bevestiging van aanmaak adminaccount</div>\n\n    <p>Geachte heer/mevrouw,</p>\n\n    <p>Wij informeren u hierbij dat er succesvol een <strong>adminaccount</strong> voor u is aangemaakt binnen ons systeem.</p>\n\n    <p><strong>Gebruikersnaam:</strong>   {user.Email}<br>\n <strong>Wachtwoord:</strong> {model.Password}<br>   <strong>Rol:</strong> Administrator</p>\n\n    <p>U kunt nu inloggen via onze beheeromgeving en beschikt over de bijbehorende beheermogelijkheden.</p>\n\n    <details>\n      <p><strong>Waar kan ik inloggen?</strong><br>\n      Ga naar <a href=\"https://beheer.example.com\">https://beheer.example.com</a> en gebruik uw gegevens om in te loggen.</p>\n\n      <p><strong>Wat als ik problemen ondervind?</strong><br>\n      Neem contact op met support via support@example.com.</p>\n    </details>\n\n    <p>Met vriendelijke groet,<br>\n    Het IT-team</p>\n\n    <div class=\"footer\">\n      Deze e-mail is automatisch gegenereerd. Antwoord hier niet op.\n    </div>\n  </div>\n</body>\n</html>\n");
                return RedirectToAction(nameof(ManageAdmins));
            }

            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        }

        // Something failed. Redisplay form
        var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

        var viewModel = new AdminManagementViewModel
        {
            AdminUsers = adminUsers,
            NewAdminModel = model
        };

        return View("ManageAdmins", viewModel);
    }

    [HttpPost("DeleteAdmin/{id}")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    //note this is a post since HttpDelete does not work
    public async Task<IActionResult> DeleteAdmin(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            TempData["ErrorMessage"] = "User not found.";
            return RedirectToAction(nameof(ManageAdmins));
        }

        // Check if last admin
        var admins = await _userManager.GetUsersInRoleAsync("Admin");

        if (admins.Count <= 1)
        {
            TempData["ErrorMessage"] = "Cannot delete the last admin user.";
            return RedirectToAction(nameof(ManageAdmins));
        }

        // Prevent admin from deleting themselves
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null) return Unauthorized();

        if (user.Id == currentUser.Id)
        {
            TempData["ErrorMessage"] = "You cannot delete your own admin account.";
            return RedirectToAction(nameof(ManageAdmins));
        }

        await _userManager.RemoveFromRoleAsync(user, "Admin");
        var result = await _userManager.DeleteAsync(user);

        if (result.Succeeded)
            TempData["SuccessMessage"] = $"Admin user {user.Email} deleted successfully.";
        else
            TempData["ErrorMessage"] = $"Failed to delete admin user {user.Email}.";

        return RedirectToAction(nameof(ManageAdmins));
    }

    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("MyOrganization");
            }

            // Get current user
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                TempData["ErrorMessage"] = "Session expired. Please login again.";
                return RedirectToAction("MyOrganization");
            }


            // Prevent self-deletion
            if (user.Id == currentUser.Id)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToAction("MyOrganization");
            }

            var organization = await _organizationManager.GetOrganizationFromUser(currentUser);

            if (organization == null)
            {
                TempData["ErrorMessage"] = "Organization not found.";
                return RedirectToAction("MyOrganization");
            }

            // Check if user is the last user of that organization
            var organizationUsers = organization.OrganizationUsers;
            if (organizationUsers.Count <= 1 && await _userManager.IsInRoleAsync(user, "Organisatie"))
            {
                TempData["ErrorMessage"] = "Cannot delete the last organization user.";
                return RedirectToAction("MyOrganization");
            }

            // Remove from organisatie role
            if (await _userManager.IsInRoleAsync(user, "Organisatie"))
                await _userManager.RemoveFromRoleAsync(user, "Organisatie");

            // Delete user
            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
                TempData["SuccessMessage"] = $"User {user.Email} deleted successfully.";
            else
                TempData["ErrorMessage"] =
                    $"Failed to delete user {user.Email}. Errors: {string.Join(", ", result.Errors)}";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting user: {ex.Message}";
        }

        return RedirectToAction("MyOrganization");
    }


    [HttpPost("Reject/{id}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id)
    {
        var organization = await _organizationManager.GetOrganizationWithContactPerson(id);
        if (organization == null)
            return NotFound();

        var contactPerson = organization.ContactPersoon;
        if (contactPerson == null)
            return NotFound();
        
        if (!string.IsNullOrWhiteSpace(contactPerson.Email))
        {
            await _emailSender.SendEmailAsync(
                contactPerson.Email,
                "Uw organisatieaccount is afgewezen",
                $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"" />
  <title>Account Afgewezen</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f4;
      font-family: Arial, sans-serif;
      color: #333333;
    }}
    .email-container {{
      max-width: 600px;
      margin: 40px auto;
      background-color: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .email-header {{
      background-color: #c0392b;
      padding: 20px;
      text-align: center;
    }}
    .email-header h1 {{
      margin: 0;
      font-size: 24px;
      color: #ffffff;
      font-weight: normal;
    }}
    .email-body {{
      padding: 20px 30px;
      line-height: 1.6;
    }}
    .email-body p {{
      margin: 0 0 16px;
    }}
    .email-footer {{
      background-color: #f0f0f0;
      padding: 15px 30px;
      font-size: 14px;
      color: #777777;
    }}
    .email-footer p {{
      margin: 0;
    }}
  </style>
</head>
<body>
  <div class=""email-container"">
    <!-- Header -->
    <div class=""email-header"">
      <h1>Account Afgewezen</h1>
    </div>

    <!-- Body -->
    <div class=""email-body"">
      <p>Geachte <strong>{contactPerson.UserName}</strong>,</p>

      <p>
        Helaas moeten wij u informeren dat uw accountaanvraag voor de organisatie 
        <strong>{organization.Name}</strong> is afgewezen. 
      </p>

      <p>
        Indien u vragen heeft over deze beslissing of verdere toelichting wenst, 
        kunt u contact opnemen met onze klantenservice.
      </p>

      <p>
        Met vriendelijke groet,<br/>
        Het Supportteam<br/>
        <em>[Naam organisatie]</em>
      </p>
    </div>

    <!-- Footer -->
    <div class=""email-footer"">
      <p>
        U ontvangt deze e-mail omdat u zich heeft geregistreerd bij <strong>[Naam organisatie]</strong>. 
        Voor vragen kunt u contact opnemen via <a href=""mailto:info@organisatie.nl"">info@organisatie.nl</a>.
      </p>
    </div>
  </div>
</body>
</html>
");
        }

        var userDeletionResult = await _userManager.DeleteAsync(contactPerson);
        if (!userDeletionResult.Succeeded)
        {
            foreach (var error in userDeletionResult.Errors)
            {
                ModelState.AddModelError(string.Empty, $"Gebruiker verwijderen mislukt: {error.Description}");
            }

        }
        return RedirectToAction(nameof(Pending));
    }
   
    [HttpPost]
    [Route("DeleteTimelijn")]
    public IActionResult DeleteTimelijn(Guid panelId, Guid timelineid)
    {
        _panelManager.DeleteTimeLine(timelineid);
        return RedirectToAction("TimeLine", new { panelId });
    }
     
    [HttpPost]
    [Route("DeleteAnnouncement")]
    public IActionResult DeleteAnnouncement(Guid panelId, Guid announcementId)
    {
        _panelManager.DeleteAnnouncement(announcementId);
        return RedirectToAction("Announcements", new { panelId });
    }

    #endregion
}