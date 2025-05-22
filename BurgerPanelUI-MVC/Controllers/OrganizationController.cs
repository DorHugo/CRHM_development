using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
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

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
public class OrganizationController : Controller
{
    private readonly DocumentProcessor _documentProcessor;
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
        DocumentProcessor documentProcessor,
        IPanelManager panelManager, IFacilitationManager facilitationManager, UserManager userManager,
        IQuestionManager questionManager, IQuestionGroupManager questionGroupManager, RoleManager<Roles> roleManager,
        LoggerFactory loggerFactory, IEmailSender emailSender)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
        _userManager = userManager;
        _questionManager = questionManager;
        _documentProcessor = documentProcessor;
        _questionGroupManager = questionGroupManager;
        _roleManager = roleManager;
        _emailSender = emailSender;
        _questionGroupManager = questionGroupManager;
        _logger = new Logger<OrganizationController>(loggerFactory);
    }

    [Route("RekrutingDashboard")]
    [Authorize(Roles = "Organisatie,Admin")]
    public async Task<ViewResult> RekrutingDashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return View();

        var organization = _organizationManager.GetOrganizationFromUser(user);
        if (organization == null)
        {
            return View(new List<PanelRecruitmentsModel>());
        }

        var panels = await _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);

        List<PanelRecruitmentsModel> panelRecruitments = new List<PanelRecruitmentsModel>();

        foreach (var panel in panels)
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = await _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panel.PanelId);
                var dto = new PanelRecruitmentsModel
                {
                    Panel = panel,
                    Recruitments = recruitment
                };
                panelRecruitments.Add(dto);
            }

        return View(panelRecruitments);
    }


    [Route("Rekruting/{panelId}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<ViewResult> Rekruting(Guid panelId)
    {
        var panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult();
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();

        if (user == null || !panel.TenantId.Equals(user.TenantId)) return View(new RecruitmentViewModel());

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
                r.TenantId = user.TenantId;
            });

            newRecruitment.ExtraQuestions = extraQuestionGroup;
        }

        var questionGroups = _recruitmentManager.GetQuestionGroupsByRecruitmentId(recruitment!.RecruitmentId);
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
            })
        });
    }

    [Route("Loting/{recruitmentId}")]
    [Authorize(Roles = "Organisatie")]
    public ViewResult Loting(Guid recruitmentId)
    {
        var recruitment = _recruitmentManager.GetRecruitmentWithQuestionGroups(recruitmentId).GetAwaiter().GetResult();
        return View(recruitment);
    }

    [Route("RecruitmentOverZicht")]
    [Authorize(Roles = "Organisatie,Admin")]
    public async Task<ViewResult> RecruitmentOverZicht()
    {
        var user = _userManager.GetUserAsync(User).Result;
        if (user == null) return View(new List<Recruitment>());

        var organization = _organizationManager.GetOrganizationFromUser(user);

        if (organization == null)
        {
            return View(new List<Recruitment>());
        }

        var panels = await _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);

        List<Recruitment> recruitments = new List<Recruitment>();

        foreach (var panel in panels)
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = await _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panel.PanelId);

                if (recruitment != null)
                    recruitments.Add(recruitment);
            }

        return View(recruitments);
    }

    [Route("Codes")]
    [Authorize(Roles = "Organisatie")]
    public async Task<ViewResult> Codes()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if (user == null) return View(new List<Recruitment>());
        var organization = _organizationManager.GetOrganizationFromUser(user);
        if (organization == null) return View(new List<Recruitment>());

        var panels = await _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);

        List<Recruitment> recruitments = new List<Recruitment>();

        foreach (var panel in panels)
            if (panel.TenantId.Equals(user.TenantId))
            {
                var recruitment = await _recruitmentManager.GetRecruitmentFromPanelIdWithCodes(panel.PanelId);

                if (recruitment != null)
                    recruitments.Add(recruitment);
            }

        return View(recruitments);
    }

    [Route("Verslagen")]
    [Authorize(Roles = "Organisatie,Admin")]
    public async Task<ViewResult> Verslagen()
    {
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return View(new List<Document>());

        var documenten = await _organizationManager.GetDocumentsForTenant(user.TenantId);
        ViewBag.Panels = await _panelManager.GetPanelsForTenant(user.TenantId);

        return View(documenten);
    }

    [Route("Dashboard")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> Dashboard()
    {
        //var totalAdviezen = await _organizationManager.GetAmountOfDocuments();
        var actievePanels = await _panelManager.GetAmountOfPanels();
        var laatsteFacilitation = (await _facilitationManager.GetFacilitationsWithPanels()).Last();

        var model = new DashboardViewModel
        {
            ActievePanels = actievePanels,
            LaatsteFacilitation = laatsteFacilitation
        };
        return View(model);
    }

    [Route("EnqueteTabel")]
    [Authorize]
    public ViewResult EnqueteTabel()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var organization = _organizationManager.GetOrganizationFromUser(user ?? throw new InvalidOperationException());
        if (organization == null)
        {
            return View(new List<PanelClass>());
        }

        var panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId).GetAwaiter()
            .GetResult();
        return View(panels);
    }

    [Route("ProjectPaginaTable")]
    [Authorize]
    public ViewResult ProjectPaginaTable()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var organization = _organizationManager.GetOrganizationFromUser(user ?? throw new InvalidOperationException());
        if (organization == null)
        {
            return View(new List<PanelClass>());
        }

        var panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId).GetAwaiter()
            .GetResult();
        return View(panels);
    }

    [Route("Enquete/{panelId}")]
    public async Task<ViewResult> Enquete(Guid panelId)
    {
        var panel = await _panelManager.GetPanelWithAllAndEnquete(panelId, false, new List<Question>(),
            DateOnly.FromDateTime(DateTime.UtcNow), null);

        if (panel == null || panel.Enquete == null) return View(new EnqueteViewModel());

        return View(new EnqueteViewModel
        {
            EnqueteId = panel.Enquete.EnqueteId.ToString(),
            Published = panel.Enquete.Published,
            AantalIngevulde = 1,
            AntalDoorgestuurt = 1,
            EndDate = panel.Enquete.EndDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            StartDate = panel.Enquete.StartDate,
            Questions = panel.Enquete.Questions
        });
    }


    [Route("MyPanels")]
    public async Task<ViewResult> MyPanels()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return View(new MyPanelsViewModel());
        }

        var organization = _organizationManager.GetOrganizationFromUser(user);
        if (organization == null)
        {
            return View(new MyPanelsViewModel());
        }

        var panels = await _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.OrganizationId);
        return View(new MyPanelsViewModel
        {
            PanelClasses = panels,
            OrganizationId = organization.OrganizationId.ToString(),
            OrganizationName = organization.Name
        });
    }

    [Route("PublishEnquete/{enqueteId}")]
    public async Task<RedirectToActionResult> PublishEnquete(Guid enqueteId, EnqueteViewModel viewModel)
    {
        var enquete = await _panelManager.GetEnqueteById(enqueteId);
        if (enquete == null)
        {
            return RedirectToAction(nameof(MyPanels));
        }

        enquete.Published = true;
        enquete.EndDate = viewModel.EndDate;
        enquete.StartDate = viewModel.StartDate;
        _panelManager.ChangeEnquete(enquete);

        var panel = await _panelManager.GetPanelFromEnquete(enquete.EnqueteId);

        if (panel == null)
        {
            return RedirectToAction(nameof(MyPanels));
        }

        _panelManager.SendMailsTooPanelParticipantsAsync(panel, "Nieuwe enquête gepubliceerd – uw mening telt!",
            $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Nieuwe enquête gepubliceerd – uw mening telt!</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f4f4f4;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f4f4f4;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <tr>
            <td style=""background-color:#0056b3; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">Nieuwe enquête gepubliceerd – uw mening telt!</h1>
            </td>
          </tr>
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>[Naam]</strong>,</p>

              <p>
                Graag informeren wij u dat er een nieuwe enquête is gepubliceerd op ons panelplatform.
                Als gewaardeerd panellid nodigen wij u uit om deel te nemen en uw mening te geven
                over een belangrijk onderwerp.
              </p>

              <p>
                <strong>Beschikbaar vanaf:</strong>
                {viewModel.StartDate.ToShortDateString()}<br>
                <strong>In te vullen tot:</strong>
                {viewModel.EndDate.ToShortDateString()}
              </p>

              <p style=""text-align:center; margin:30px 0;"">
                <a href=""{_userManager.GetUrlForView("PanelLid/Enquete")}""
                   style=""display:inline-block; padding:12px 24px; background-color:#28a745;
                          color:#ffffff; text-decoration:none; border-radius:4px; font-weight:bold;"">
                  Naar de enquête
                </a>
              </p>

              <p>
                Uw bijdrage is van groot belang en helpt ons waardevolle inzichten te verzamelen.
                Het invullen van de enquête neemt slechts enkele minuten van uw tijd in beslag.
              </p>

              <p>
                Wij danken u bij voorbaat voor uw medewerking.
              </p>

              <p style=""margin-top:40px;"">
                Met vriendelijke groet,<br>
                Het Panelteam<br>
                <em>[Naam organisatie]</em>
              </p>
            </td>
          </tr>
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} [Naam organisatie]. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");
        return RedirectToAction("Enquete", new { id = panel.PanelId });
    }


    [Route("ProjectPagina/{panelId}")]
    public async Task<ViewResult> ProjectPagina(Guid panelId)
    {
        var panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult();
        var projectPagina = await _panelManager.GetProjectPaginaDocumentFromPanelId(panelId);

        if (projectPagina is null)
        {
            _organizationManager.AddDocumentToPanel("ProjectPagina", Encoding.UTF8.GetBytes("\n"), ".txt",
                panel.PanelId, DateTime.UtcNow, Visibility.Prive);

            var documents = await _panelManager.GetDocumentsFromPanel(panel.PanelId);
            var aanbevelingen = (await _panelManager.GetRecommendations()).ToList();

            return View(new ProjectPaginaDto
            {
                PanelId = panel.PanelId,
                Documents = documents.Select(d => new DocumentViewModel
                {
                    DocumentId = d.DocumentId.ToString(),
                    Title = d.Title,
                    Content = _documentProcessor
                        .ProcessDocument(d.Data, d.FileType ?? throw new InvalidOperationException(), false)
                        .GetAwaiter().GetResult(),
                    Visibility = d.Visibility.ToString(),
                    ReleaseDate = d.CreatedAt.ToShortDateString()
                }),
                Aanbevelingen = aanbevelingen.Select(a => new AanbevelingViewModel
                {
                    Title = a.Title,
                    Description = a.Description,
                    DueDate = a.DueDate.ToShortDateString(),
                    Votes = a.Votes.Count()
                })
            });
        }

        var content = _documentProcessor
            .ProcessDocument(projectPagina.Data, projectPagina.FileType ?? throw new InvalidOperationException(), false)
            .GetAwaiter()
            .GetResult();
        var lines = content.Split('\n');
        var title = lines[0];
        var description = string.Join('\n', lines.Skip(1));
        var documentsReturn = await _panelManager.GetDocumentsFromPanel(panel.PanelId);
        var recommendationsReturn = (await _panelManager.GetRecommendations()).ToList();

        return View(new ProjectPaginaDto
        {
            PanelId = panel.PanelId,
            Title = title,
            Description = description,
            Documents = documentsReturn.Select(d => new DocumentViewModel
            {
                Title = d.Title,
                Content = _documentProcessor
                    .ProcessDocument(d.Data, d.FileType ?? throw new InvalidOperationException(), false).GetAwaiter()
                    .GetResult(),
                Visibility = d.Visibility.ToString(),
                ReleaseDate = d.CreatedAt.ToShortDateString()
            }),
            Aanbevelingen = recommendationsReturn.Select(a => new AanbevelingViewModel
            {
                Title = a.Title,
                Description = a.Description,
                DueDate = a.DueDate.ToShortDateString(),
                Votes = a.Votes.Count()
            })
        });
    }


    [Route("SendMail")]
    [Authorize(Roles = "Organisatie")]
    public async Task<RedirectToActionResult> SendMail(EmailViewModel emailViewModel)
    {
        var recruitment =
            await _recruitmentManager.GetRecruitmentWithPanelAndParticipants(emailViewModel.RecruitmentId);
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if (user == null || recruitment?.Panel == null || emailViewModel.Subject == null ||
            emailViewModel.Body == null || !recruitment.Panel.TenantId.Equals(user.TenantId))
            return RedirectToAction("Index", "Home");

        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment, emailViewModel.Subject, emailViewModel.Body);
        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment, emailViewModel.Subject, emailViewModel.Body);

        return RedirectToAction("Mails", new { recruitmentId = emailViewModel.RecruitmentId });
    }

    [Route("Mails/{recruitmentId}")]
    public ViewResult Mails(Guid recruitmentId)
    {
        return View(new EmailViewModel
        {
            RecruitmentId = recruitmentId
        });
    }

    #region Organization user management

    [HttpGet("ManageOrganizationUsers")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> ManageOrganizationUsers()
    {
        var users = await _userManager.GetUsersInRoleAsync("Organisatie");
        var viewmodel = new UserManagementViewModel
        {
            Users = users,
            NewUserModel = new NewUserModel()
        };
        return View(viewmodel);
    }

    [HttpPost("CreateOrganizationUser")]
    [Authorize(Roles = "Organisatie")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrganizationUser(NewUserModel newUserModel)
    {
        if (ModelState.IsValid)
        {
            var organization = _organizationManager.GetOrganizationFromUser(
                _userManager.GetUserAsync(User).GetAwaiter().GetResult() ?? throw new InvalidOperationException());
            if (organization == null)
            {
                return RedirectToAction(nameof(ManageOrganizationUsers));
            }

            var newUser = new UserClass(newUserModel.FirstName + " " + newUserModel.LastName, Guid.NewGuid().ToString(),
                Role.Organisatie, true, newUserModel.Email, string.Empty,
                await _roleManager.FindByNameAsync("Organisatie") ?? new OrganisatieRole());
            newUser.UserName = (newUser.UserName ?? string.Empty).Replace(" ", "");
            newUser.TenantId = organization.TenantId;
            newUser.EmailConfirmed = true;
            var organizationUser = new OrganizationUser(organization, newUser);
            newUser.Organization = organizationUser;
            organization.OrganizationUsers.Add(organizationUser);
            await _userManager.CreateAsync(newUser, newUserModel.Password);
            await _userManager.AddToRoleAsync(newUser, "Organisatie");
            await _organizationManager.ChangeAsync(organization);
            await _emailSender.SendEmailAsync(newUser.Email ?? throw new InvalidOperationException(), "U bent toegevoegd aan een organisatie!", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Uw organisatie‐account is aangemaakt</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#007acc; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">Welkom bij {organization.Name}</h1>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>{newUserModel.FirstName} {newUserModel.LastName}</strong>,</p>

              <p>
                Er is een nieuw gebruikersaccount voor uw organisatie aangemaakt met dit e-mailadres:
                <strong>{newUserModel.Email}</strong>.
              </p>

              <p>
                U kunt nu inloggen via ons portaal om uw account te beheren en toegang te krijgen
                tot alle organisatie‐functies.
              </p>

              <p style=""text-align:center; margin:30px 0;"">
                <a href=""{_userManager.GetUrlForView("Account/Login")}""
                   style=""display:inline-block; padding:12px 24px; background-color:#28a745;
                          color:#ffffff; text-decoration:none; border-radius:4px; font-weight:bold;"">
                  Naar de loginpagina
                </a>
              </p>

              <p>
                Mocht u vragen hebben of hulp nodig hebben bij het inloggen, neem dan contact op
                met onze supportafdeling via <a href=""mailto:burgerpanelplatforminfo@gmail.com"">burgerpanelplatforminfo@gmail.com</a>.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het {organization.Name} Team
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} [Naam organisatie]. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");
            TempData["SuccessMessage"] = "User created successfully!";
            return RedirectToAction(nameof(ManageOrganizationUsers));
        }

        TempData["ErrorMessage"] = "Please correct the errors in the form";
        return RedirectToAction(nameof(ManageOrganizationUsers));
    }

    #endregion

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
        await _emailSender.SendEmailAsync(organization.ContactPersoon.Email ?? throw new InvalidOperationException(), "Je organisatie is approved!", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Uw organisatie is goedgekeurd</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#007acc; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">Organisatie goedgekeurd</h1>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>{organization.ContactPersoon.UserName}</strong>,</p>

              <p>
                Met plezier delen wij u mee dat uw organisatie
                <strong>{organization.Name}</strong> zojuist is goedgekeurd.
                Er is tevens een gebruikersaccount voor u aangemaakt.
              </p>

              <p>
                <strong>Uw inloggegevens:</strong><br>
                E‑mail: <code>{organization.ContactPersoon.Email}</code><br>
              </p>

              <p style=""color:#d9534f; font-weight:bold;"">
                Let op: wijzig na de eerste keer inloggen direct uw wachtwoord.
              </p>

              <p>
                U kunt inloggen via onderstaande knop om uw organisatie‑dashboard te bekijken
                en uw gegevens verder in te richten.
              </p>

              <p style=""text-align:center; margin:30px 0;"">
                <a href=""{_userManager.GetUrlForView("Account/Login")}""
                   style=""display:inline-block; padding:12px 24px; background-color:#28a745;
                          color:#ffffff; text-decoration:none; border-radius:4px; font-weight:bold;"">
                  Naar de loginpagina
                </a>
              </p>

              <p>
                Heeft u vragen of hulp nodig? Neem dan gerust contact op met onze support
                via <a href=""mailto:burgerpanelplatforminfo@gmail.com"">burgerpanelplatforminfo@gmail.com</a>.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het samen beslissen Team
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} samenbeslissen. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");
        return RedirectToAction(nameof(Pending));
    }

    [HttpPost("Reject/{id}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id)
    {
        var organization = await _organizationManager.GetOrganizationWithContactPerson(id);
        if (organization == null) return NotFound();
        var succeeded = await _organizationManager.RemoveAsync(organization);
        if (!succeeded) return NotFound();
        await _emailSender.SendEmailAsync(organization.ContactPersoon.Email ?? throw new InvalidOperationException(), "Je organisatie is niet geaccepteerd", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Uw organisatieaanmelding is afgewezen</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#d9534f; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">Organisatieaanmelding afgewezen</h1>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>{organization.ContactPersoon.UserName}</strong>,</p>

              <p>
                Hartelijk dank voor uw interesse in deelname aan ons platform.
                Helaas moeten wij u informeren dat de aanmelding van uw organisatie
                <strong>{organization.Name}</strong> niet is goedgekeurd.
              </p>

              <p>
                Deze beslissing is genomen na zorgvuldige toetsing aan onze
                toelatingscriteria en de huidige behoeften van het platform.
              </p>

              <p>
                U kunt bij vragen of opmerkingen over deze afwijzing contact met ons opnemen
                via <a href=""mailto:burgerpanelplatforminfo@gmail.com"">burgerpanelplatforminfo@gmail.com</a>.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het samen beslissen Team
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} samenbeslissen. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");
        await _userManager.DeleteAsync(organization.ContactPersoon);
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
        _logger.LogInformation("Admin: " + await _userManager.GetUserAsync(User) +
                               " has logged into the manage admins page");
        return View(viewModel);
    }

    [HttpPost("CreateAdmin")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAdmin([Bind(Prefix = "NewAdminModel")] CreateAdminViewModel model)
    {
        if (ModelState.IsValid)
        {
            _logger.LogInformation("Creating admin for mail " + model.Email);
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
                    $"<!DOCTYPE html>\n<html lang=\"nl\">\n<head>\n  <meta charset=\"UTF-8\">\n  <title>Adminaccount Aangemaakt</title>\n  <style>\n    body {{\n      font-family: Arial, sans-serif;\n      background-color: #f4f4f4;\n      padding: 20px;\n      color: #333;\n    }}\n    .email-container {{\n      max-width: 600px;\n      margin: auto;\n      background-color: #ffffff;\n      padding: 30px;\n      border-radius: 8px;\n      box-shadow: 0 2px 6px rgba(0,0,0,0.1);\n    }}\n    .header {{\n      font-size: 20px;\n      font-weight: bold;\n      margin-bottom: 20px;\n    }}\n    details {{\n      margin-top: 20px;\n      background-color: #f9f9f9;\n      padding: 10px;\n      border: 1px solid #ccc;\n      border-radius: 6px;\n    }}\n    summary {{\n      cursor: pointer;\n      font-weight: bold;\n      color: #0066cc;\n    }}\n    .footer {{\n      margin-top: 30px;\n      font-size: 12px;\n      color: #888;\n    }}\n  </style>\n</head>\n<body>\n  <div class=\"email-container\">\n    <div class=\"header\">Bevestiging van aanmaak adminaccount</div>\n\n    <p>Geachte heer/mevrouw,</p>\n\n    <p>Wij informeren u hierbij dat er succesvol een <strong>adminaccount</strong> voor u is aangemaakt binnen ons systeem.</p>\n\n    <p><strong>Gebruikersnaam:</strong>   {user.Email}<br>\n <strong>Wachtwoord:</strong> {model.Password}<br>   <strong>Rol:</strong> Administrator</p>\n\n    <p>U kunt nu inloggen via onze beheeromgeving en beschikt over de bijbehorende beheermogelijkheden.</p>\n\n    <details>\n      <p><strong>Waar kan ik inloggen?</strong><br>\n      Ga naar <a href=\"https://samenbeslissen.be\">https://samenbeslissen.be</a> en gebruik uw gegevens om in te loggen.</p>\n\n      <p><strong>Wat als ik problemen ondervind?</strong><br>\n      Neem contact op met support via burgerpanelplatforminfo@gmail.com.</p>\n    </details>\n\n    <p>Met vriendelijke groet,<br>\n    Het IT-team</p>\n\n    <div class=\"footer\">\n      Deze e-mail is automatisch gegenereerd. Antwoord hier niet op.\n    </div>\n  </div>\n</body>\n</html>\n");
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
        {
            TempData["SuccessMessage"] = $"Admin user {user.Email} deleted successfully.";
            await _emailSender.SendEmailAsync(user.Email ?? throw new InvalidOperationException(), "Your admin account has been deleted", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Beheerdersaccount verwijderd</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#d9534f; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">Beheerdersaccount verwijderd</h1>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>{user.UserName}</strong>,</p>

              <p>
                Hierbij bevestigen wij dat uw beheerdersaccount
                op {DateTime.Now:dd-MM-yyyy} is verwijderd.
              </p>

              <p>
                U heeft geen toegang meer tot het beheerderspaneel en gerelateerde beheerfuncties.
              </p>

              <p>
                Mocht u vragen hebben over deze wijziging of nog gegevens nodig hebben,
                neem dan contact op met onze support via
                <a href=""mailto:burgerpanelplatforminfo@gmail.com"">burgerpanelplatforminfo@gmail.com</a>.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het samenBeslissen Team
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} [Naam organisatie]. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");
        }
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
                return RedirectToAction(nameof(ManageOrganizationUsers));
            }

            // Get current user
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                TempData["ErrorMessage"] = "Session expired. Please login again.";
                return RedirectToAction(nameof(ManageOrganizationUsers));
            }


            // Prevent self-deletion
            if (user.Id == currentUser.Id)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(ManageOrganizationUsers));
            }

            var organization = _organizationManager.GetOrganizationFromUser(currentUser);
            if (organization == null)
            {
                TempData["ErrorMessage"] = "Organization not found.";
                return RedirectToAction(nameof(ManageOrganizationUsers));
            }

            // Check if user is the last user of that organization
            var organizationUsers = organization.OrganizationUsers;
            if (organizationUsers.Count <= 1 && await _userManager.IsInRoleAsync(user, "Organisatie"))
            {
                TempData["ErrorMessage"] = "Cannot delete the last organization user.";
                return RedirectToAction(nameof(ManageOrganizationUsers));
            }

            // Remove from organisatie role
            if (await _userManager.IsInRoleAsync(user, "Organisatie"))
                await _userManager.RemoveFromRoleAsync(user, "Organisatie");

            // Delete user
            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"User {user.Email} deleted successfully.";
                await _emailSender.SendEmailAsync(user.Email ?? throw new InvalidOperationException(), "You have been removed from an organization", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Verwijdering uit organisatie</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#d9534f; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">U bent verwijderd uit de organisatie</h1>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>{user.UserName}</strong>,</p>

              <p>
                Hierbij informeren wij u dat uw toegang tot de organisatie 
                <strong>{organization.Name}</strong> op {DateTime.Now:dd-MM-yyyy} is ingetrokken.
              </p>

              <p>
                U heeft vanaf dit moment geen toegang meer tot het organisatie‑dashboard
                en bijbehorende functionaliteiten.
              </p>

              <p>
                Indien u vragen heeft over deze wijziging of als u van mening bent dat
                deze verwijdering onterecht is, kunt u contact opnemen met onze support
                via <a href=""mailto:burgerpanelplatforminfo@gmail.com"">burgerpanelplatforminfo@gmail.com</a>.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het <em>{organization.Name}</em> Team
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} {organization.Name}. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");
            }
            else
                TempData["ErrorMessage"] =
                    $"Failed to delete user {user.Email}. Errors: {string.Join(", ", result.Errors)}";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting user: {ex.Message}";
        }

        return RedirectToAction(nameof(ManageOrganizationUsers));
    }

    #endregion
}