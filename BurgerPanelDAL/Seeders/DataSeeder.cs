using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelDAL.Seeders;

public class DataSeeder(BurgerPanelDbContext context)
{
    //TODO implement criteria
    public async Task Seed(IConfiguration config)
    {
        var tenantId = config["AvailableTenants:Tenants:0:Id"] ?? throw new ArgumentNullException(nameof(config));

        await context.Tenants.AddAsync(new Tenant(tenantId, tenantId));

        #region DefaultQuestions

        List<Question> defaultQuestions = new List<Question>();

        #region Geslacht

        var options = new List<Option>
        {
            new Option("Man", 1),
            new Option("Vrouw", 2)
        };
        var defaultQuestion1 = new Question("Geslacht", options, null);
        context.Questions.Add(defaultQuestion1);
        defaultQuestions.Add(defaultQuestion1);

        #endregion

        #region Huidige nationaliteit

        options =
        [
            new Option("Belgische", 1),
            new Option("niet-belgische(EU nationaliteit)", 2),
            new Option("niet-belgische(niet EU nationaliteit)", 3)
        ];

        var defaultQuestion2 = new Question("Huidige nationaliteit", options, null);
        context.Questions.Add(defaultQuestion2);
        defaultQuestions.Add(defaultQuestion2);

        #endregion

        #region Geboorte nationaliteit

        options =
        [
            new Option("Belgische", 1),
            new Option("niet-belgische(EU nationaliteit)", 2),
            new Option("niet-belgische(niet EU nationaliteit)", 3)
        ];
        var defaultQuestion3 = new Question("Geboorte nationaliteit", options, null);
        context.Questions.Add(defaultQuestion3);
        defaultQuestions.Add(defaultQuestion3);

        #endregion

        #region Herkomst

        options =
        [
            new Option("Belgische", 1),
            new Option("niet-belgische(EU nationaliteit)", 2),
            new Option("niet-belgische(niet EU nationaliteit)", 3)
        ];

        var defaultQuestion4 = new Question("Herkomst", options, null);
        context.Questions.Add(defaultQuestion4);
        defaultQuestions.Add(defaultQuestion4);

        #endregion

        #region Positie in huishouden

        options =
        [
            new Option("alleenwoned", 1),
            new Option("alleenstaande ouder kind bij alleenstaande", 2),
            new Option("ouder gehuwd zonder kinderen", 3),
            new Option("kind bij gehuwd paar", 4),
            new Option("ongehuwd samenwonend met kind(eren)", 4),
            new Option("ongehuwd samenwonend zonder kind(eren)", 5),
            new Option("kind bij ongehuwd samenwonend paar", 6),
            new Option("inwonende andere persoon andere persoon", 7)
        ];

        var defaultQuestion5 = new Question("Positie in huishouden", options, null);
        context.Questions.Add(defaultQuestion5);
        defaultQuestions.Add(defaultQuestion5);

        #endregion

        #region Leeftijd

        options =
        [
            new Option("0-11", 1),
            new Option("12-17", 2),
            new Option("18-24", 3),
            new Option("25-49", 4),
            new Option("50-64", 5),
            new Option("65+", 6)
        ];


        var defaultQuestion6 = new Question("Leeftijd", options, null);
        context.Questions.Add(defaultQuestion6);
        defaultQuestions.Add(defaultQuestion6);

        #endregion

        defaultQuestions.Reverse();

        await context.SaveChangesAsync();

        #endregion

        #region QuestionGroups

        var recruitmentQuestionGroup = new QuestionGroup
        {
            Questions = defaultQuestions,
            Codes = new List<Code>(),
            Name = "DefaultQuestions",
            isLotingGroup = false,
            isExtraQuestions = false,
            TenantId = tenantId
        };

        context.QuestionGroups.Add(recruitmentQuestionGroup);

        #endregion

        #region Organizations

        var organization = new OrganizationClass("TestOrganization")
            { TenantId = tenantId, IsActive = true };
        var boss = context.Users.SingleOrDefault(a => a.UserName == "Test@gmail.com");
        organization.ContactPersoon = boss ?? throw new NullReferenceException();
        var organizationUser = new OrganizationUser(organization, boss) { TenantId = tenantId };
        organization.OrganizationUsers.Add(organizationUser);
        context.Organizations.Add(organization);
        await context.SaveChangesAsync();

        #endregion

        #region Phases

        var phases = new List<Phase> { new Phase("Rekrutering", PhaseType.Rekrutering) };
        context.Phases.AddRange(phases);
        await context.SaveChangesAsync();

        #endregion

        #region Panels

        var panel = new PanelClass("Mobiliteit", organization, phases)
        {
            TenantId = tenantId
        };
        var panel2 = new PanelClass("Energie & Klimaat", organization, phases)
        {
            TenantId = tenantId
        };
        var panel3 = new PanelClass("Woonbeleid", organization, phases)
        {
            TenantId = tenantId
        };

        var panelss = new PanelClass("Test", organization, phases)
        {
            TenantId = tenantId
        };
        context.Panels.Add(panelss);
        context.Panels.Add(panel2);
        context.Panels.Add(panel3);
        await context.SaveChangesAsync();

        #endregion

        #region Draw

        var draw = new Draw(true, 1);
        draw.Users.Add(context.Users.First());

        #endregion

        #region Recruitments Test

        var recruitment1 = new Recruitment
        {
            Panel = panel,
            Gemeente = "Antwerpen",
            SizeOfRecruitment = 10
        };

        #region QuestionGroup+usedQuestions

        var questionGroup = new QuestionGroup
        {
            Recruitment = recruitment1,
            Name = "Test Groep 1",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 50
        };
        var used1 = new UsedQuestion
        {
            Option = defaultQuestion1.Options.First(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup
        };
        var used2 = new UsedQuestion
        {
            Option = defaultQuestion2.Options.First(),
            Question = defaultQuestion2,
            QuestionGroup = questionGroup
        };

        var questionGroup2 = new QuestionGroup
        {
            Recruitment = recruitment1,
            Name = "Test Groep 2",
            isLotingGroup = true,
            isExtraQuestions = false,
            Percentage = 50
        };
        var extraQuestions = new QuestionGroup
        {
            RecruitmentId = recruitment1.RecruitmentId,
            Name = "Extra Questions",
            isLotingGroup = false,
            isExtraQuestions = true,
            TenantId = tenantId
        };
        recruitment1.ExtraQuestions = extraQuestions;
        var used3 = new UsedQuestion
        {
            Option = defaultQuestion1.Options.First(),
            Question = defaultQuestion1,
            QuestionGroup = questionGroup2
        };
        var used4 = new UsedQuestion
        {
            Option = defaultQuestion4.Options.First(),
            Question = defaultQuestion4,
            QuestionGroup = questionGroup2
        };

        #endregion


        recruitment1.DefaultQuestionsGroups.Add(questionGroup);
        recruitment1.DefaultQuestionsGroups.Add(questionGroup2);
        recruitment1.Draws.Add(draw);
        context.Recruitments.Add(recruitment1);
        context.QuestionGroups.Add(questionGroup);
        context.QuestionGroups.Add(questionGroup2);
        context.UsedQuestions.Add(used1);
        context.UsedQuestions.Add(used2);
        context.UsedQuestions.Add(used3);
        context.UsedQuestions.Add(used4);
        await context.SaveChangesAsync();

        #endregion

        #region Facilitations

        var facilitation =
            new Facilitation(organization, panel, DateTime.UtcNow.AddDays(12), 20, Facilitation.MeetingType.Fysiek)
                { TenantId = tenantId };
        context.Facilitations.Add(facilitation);
        await context.SaveChangesAsync();

        #endregion

        #region Documents

        var now = DateTime.UtcNow;

        var documents = new List<Document>
        {
            new(Guid.NewGuid(), "Advies Mobiliteit", panel, panel.PanelId, Visibility.Publiek,
                await File.ReadAllBytesAsync("wwwroot/dummy1.pdf"), now.AddDays(-30), ".pdf"),
            new(Guid.NewGuid(), "Klimaatplan Burgerideeën", panel, panel.PanelId, Visibility.PanelLeden,
                await File.ReadAllBytesAsync("wwwroot/dummy2.pdf"), now.AddDays(-20), ".pdf"),
            new(Guid.NewGuid(), "Advies Jeugdbeleid", panel, panel.PanelId, Visibility.Publiek,
                await File.ReadAllBytesAsync("wwwroot/dummy3.pdf"), now.AddDays(-15), ".pdf"),
            new(Guid.NewGuid(), "Voorstel Groene Ruimte", panel, panel.PanelId, Visibility.Prive,
                await File.ReadAllBytesAsync("wwwroot/dummy4.pdf"), now.AddDays(-10), ".pdf"),
            new(Guid.NewGuid(), "Burgerbevraging Mobiliteit", panel, panel.PanelId, Visibility.Publiek,
                await File.ReadAllBytesAsync("wwwroot/dummy5.pdf"), now.AddDays(-5), ".pdf")
        };

        context.Documents.AddRange(documents);
        await context.SaveChangesAsync();

        #endregion

        #region Enquete

        var enquete = new Enquete
        {
            Published = false
        };

        var question1 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe vond u het verloop van de burgerpanel?"
        };
        var question2 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe was de ervaring met bijeenkomsten online?"
        };
        var question3 = new Question
        {
            Enquete = enquete,
            QuestionText = "Hoe was de ervaring met bijeenkomsten in persoon?"
        };

        #region options

        question1.Options.Add(new Option("Zeer tevreden", 1));
        question1.Options.Add(new Option("tevreden", 2));
        question1.Options.Add(new Option("Neutraal", 3));
        question1.Options.Add(new Option("Ontevreden", 4));
        question1.Options.Add(new Option("Zeer Ontevreden", 5));

        question2.Options.Add(new Option("Zeer tevreden", 1));
        question2.Options.Add(new Option("tevreden", 2));
        question2.Options.Add(new Option("Neutraal", 3));
        question2.Options.Add(new Option("Ontevreden", 4));
        question2.Options.Add(new Option("Zeer Ontevreden", 5));

        question3.Options.Add(new Option("Zeer tevreden", 1));
        question3.Options.Add(new Option("tevreden", 2));
        question3.Options.Add(new Option("Neutraal", 3));
        question3.Options.Add(new Option("Ontevreden", 4));
        question3.Options.Add(new Option("Zeer Ontevreden", 5));

        #endregion

        enquete.Questions.Add(question1);
        enquete.Questions.Add(question2);
        enquete.Questions.Add(question3);

        context.Enquetes.Add(enquete);
        panel.Enquete = enquete;
        context.Panels.Update(panel);
        await context.SaveChangesAsync();

        #endregion


        context.ChangeTracker.Clear();
    }
}