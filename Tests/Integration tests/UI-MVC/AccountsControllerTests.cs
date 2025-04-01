using System.Net.Http.Json;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using Microsoft.Extensions.DependencyInjection;
using Tests.Config;

public class AccountsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactoryWithMockAuth<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactoryWithMockAuth<Program> _factory;

    public AccountsControllerIntegrationTests(CustomWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BurgerPanelDbContext>();

        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();

        var questionGroup = new QuestionGroup { QuestionGroupId = Guid.NewGuid(), Name = "Test Group" };
        dbContext.QuestionGroups.Add(questionGroup);
        dbContext.SaveChanges();

        var organization = new OrganizationClass { Name = "test" };
        dbContext.Organizations.Add(organization);
        dbContext.SaveChanges();

        var panel = new PanelClass
            { Topic = "test", Participants = new List<PanelParticipant>(), Organization = organization };
        dbContext.Panels.Add(panel);
        dbContext.SaveChanges();

        var recruitment = new Recruitment { RecruitmentId = Guid.NewGuid(), Panel = panel };
        dbContext.Recruitments.Add(recruitment);
        dbContext.SaveChanges();

        var code = new Code(questionGroup, "validCode") { SignedUp = false };
        dbContext.Codes.Add(code);
        dbContext.SaveChanges();

        recruitment.DefaultQuestions.Add(questionGroup);
        dbContext.Recruitments.Update(recruitment);
        dbContext.SaveChanges();
    }

    [Fact]
    public async Task LoginWithCode_ValidCode_ReturnsRedirectUrl()
    {
        // Act
        var response = await _client.PostAsync("/api/Accounts/LoginWithCode/validCode", null);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var jsonResponse = await response.Content.ReadFromJsonAsync<dynamic>();
        Assert.NotNull(jsonResponse);
        Assert.Contains("redirectUrl", jsonResponse.ToString());
    }

    [Fact]
    public async Task GetQrcode_ValidRequest_ReturnsImage()
    {
        // Act
        var response = await _client.GetAsync("/api/Accounts/qrcode/testQR");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal("image/png", response.Content.Headers.ContentType?.MediaType);
    }
}