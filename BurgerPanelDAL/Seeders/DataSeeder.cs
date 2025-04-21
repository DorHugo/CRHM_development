using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.Seeders;

public class DataSeeder
{
    private readonly BurgerPanelDbContext _context;

    public DataSeeder(BurgerPanelDbContext context)
    {
        _context = context;
    }


    //TODO implement criteria
    public void Seed()
    {
        #region DefaultQuestions
        List<Question> defaultQuestions = new List<Question>();
        
        #region Geslacht

        var options = new List<Option>();
        options.Add(new Option("Man"));
        options.Add(new Option("Vrouw"));
        var defaultQuestion1 = new Question("Geslacht", options, null);
        _context.Questions.Add(defaultQuestion1);
        defaultQuestions.Add(defaultQuestion1);

        #endregion
        #region Huidige nationaliteit

        options = new List<Option>();
        options.Add(new Option("Belgische"));
        options.Add(new Option("niet-belgische(EU nationaliteit)"));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)"));

        var defaultQuestion2 = new Question("Huidige nationaliteit", options, null);
        _context.Questions.Add(defaultQuestion2);
        defaultQuestions.Add(defaultQuestion2);
        
        #endregion
        #region Geboorte nationaliteit
        
        options = new List<Option>();
        options.Add(new Option("Belgische"));
        options.Add(new Option("niet-belgische(EU nationaliteit)"));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)"));
        var defaultQuestion3 = new Question("Geboorte nationaliteit", options, null);
        _context.Questions.Add(defaultQuestion3);
        defaultQuestions.Add(defaultQuestion3);
        
        #endregion
        #region Herkomst
        
        options = new List<Option>();
        options.Add(new Option("Belgische"));
        options.Add(new Option("niet-belgische(EU nationaliteit)"));
        options.Add(new Option("niet-belgische(niet EU nationaliteit)"));
        
        var defaultQuestion4 = new Question("Herkomst", options, null);
        _context.Questions.Add(defaultQuestion4);
        defaultQuestions.Add(defaultQuestion4);
        
        #endregion
        #region Positie in huishouden
        
        options = new List<Option>();
        options.Add(new Option("alleenwoned"));
        options.Add(new Option("aleenstaande ouder kind bij alleenstaande"));
        options.Add(new Option("ouder gehuwd zonder kinderen"));
        options.Add(new Option("kind bij gehuwd paar"));
        options.Add(new Option("ongehuwd samenwonend met kind(eren)"));
        options.Add(new Option("ongehuwd samenwonend zonder kind(eren)"));
        options.Add(new Option("kind bij ongehuwd samenwonend paar"));
        options.Add(new Option("inwonende andere persoon andere persoon"));

        var defaultQuestion5 = new Question("Positie in huishouden", options, null);
        _context.Questions.Add(defaultQuestion5);
        defaultQuestions.Add(defaultQuestion5);
        
        #endregion
        #region Leeftijd
        
        options = new List<Option>();
        options.Add(new Option("0-11"));
        options.Add(new Option("12-17"));
        options.Add(new Option("18-24"));
        options.Add(new Option("25-49"));
        options.Add(new Option("50-64"));
        options.Add(new Option("65+"));


        var defaultQuestion6 = new Question("Leeftijd", options, null);
        _context.Questions.Add(defaultQuestion6);
        defaultQuestions.Add(defaultQuestion6);
        
        #endregion

        defaultQuestions.Reverse();
        
        _context.SaveChanges();
        #endregion

        #region QuestionGroups

        var recruitmentQuestionGroup = new List<QuestionGroup>();
        recruitmentQuestionGroup.Add(new QuestionGroup
        {
            Questions = defaultQuestions,
            Codes = new (),
            isLotingGroup = false,
            isExtraQuestions = false,
            TenantId = "tenant1"
        });
        
        #endregion

        #region Organizations

        OrganizationClass organization = new OrganizationClass("TestOrganization"){TenantId = "tenant1"};
        var boss = new UserClass
        {
            UserName = "BigBoss",
            Email = "BigBoss@gmail.com",
            EmailConfirmed = true,
            TenantId = "tenant1"
        };
        
        OrganizationClass defaultOrganiation = new OrganizationClass("DefaultOrganization"){TenantId = "tenant1"};

        _context.Users.Add(boss);
        organization.ContactPersoon = boss;
        _context.Organizations.Add(organization);
        _context.Organizations.Add(defaultOrganiation);
        _context.SaveChanges();

        
        #endregion
        
        #region Phases
        
        var phases = new List<Phase>();
        phases.Add(new Phase("Rekrutering", PhaseType.Rekrutering));
        _context.Phases.AddRange(phases);
        _context.SaveChanges();
        
        #endregion

        #region Panels
        
        var panel = new PanelClass("Mobiliteit", organization, phases){TenantId = "tenant1"};
        var panel2 = new PanelClass("Energie & Klimaat", organization, phases){TenantId = "tenant1"};
        var panel3 = new PanelClass("Woonbeleid", organization, phases){TenantId = "tenant1"};

        _context.Panels.AddRange(panel, panel2, panel3);
        _context.SaveChanges();

        
        #endregion

        #region Draw
        var alleUsers = _context.Users
            .IgnoreQueryFilters()
            .ToList();
        
        Draw draw = new Draw(true, 1);
        draw.Users.Add(alleUsers.First());

        #endregion

        #region Recruitments
        var recruitmentQuestionGroup1 = new List<QuestionGroup>
        {
            new()
            {
                Questions = defaultQuestions,
                Codes = new List<Code>(),
                isLotingGroup = false,
                isExtraQuestions = false,
                TenantId = "tenant1"
            }
        };
        _context.QuestionGroups.AddRange(recruitmentQuestionGroup1);
        _context.SaveChanges();
        
        var user = _context.Users.FirstOrDefault();
        if (user != null) draw.Users.Add(user);
        _context.Draws.Add(draw);
        _context.SaveChanges();

        Recruitment recruitment1 = new Recruitment(panel, recruitmentQuestionGroup1) 
        { 
            ExtraQuestions = new QuestionGroup() { TenantId = "tenant1" },
            //TenantId = "tenant1" // 👈 Verplicht voor ITenanted
        };
        recruitment1.Draws.Add(draw);

        _context.Recruitments.Add(recruitment1);
        _context.SaveChanges();
        #endregion
        
        #region Documents

        var now = DateTime.Now;

        var documents = new List<Document>
        {
            new (Guid.NewGuid(), "Advies Mobiliteit", panel, panel.PanelId, Visibility.Publiek, File.ReadAllBytes("wwwroot/dummy1.pdf"), now.AddDays(-30), ".pdf"),
            new (Guid.NewGuid(), "Klimaatplan Burgerideeën", panel, panel.PanelId, Visibility.PanelLeden, File.ReadAllBytes("wwwroot/dummy2.pdf"), now.AddDays(-20), ".pdf"),
            new (Guid.NewGuid(), "Advies Jeugdbeleid", panel, panel.PanelId, Visibility.Publiek, File.ReadAllBytes("wwwroot/dummy3.pdf"), now.AddDays(-15), ".pdf"),
            new (Guid.NewGuid(), "Voorstel Groene Ruimte", panel, panel.PanelId, Visibility.Prive, File.ReadAllBytes("wwwroot/dummy4.pdf"), now.AddDays(-10), ".pdf"),
            new (Guid.NewGuid(), "Burgerbevraging Mobiliteit", panel, panel.PanelId, Visibility.Publiek, File.ReadAllBytes("wwwroot/dummy5.pdf"), now.AddDays(-5), ".pdf"),
        };

        _context.Documents.AddRange(documents);
        _context.SaveChanges();
        #endregion
        
        
        _context.ChangeTracker.Clear();
    }
}