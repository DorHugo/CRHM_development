using Microsoft.AspNetCore.Mvc.Testing;
using Tests.IntegrationTests.Config;
using Xunit;

namespace BurgerPanelUI_MVC.Tests.IntegrationTests;

public class RekruteringControllerTests : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;

    public RekruteringControllerTests(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }
    
    //MVC Testing
    //Protection

    [Fact]
    public Task RekruteringController_Index_Test()
    {
        //Arange
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions{AllowAutoRedirect = false});
        //TODO
        return new Task(async () => await client.GetAsync("/"));
    }
}