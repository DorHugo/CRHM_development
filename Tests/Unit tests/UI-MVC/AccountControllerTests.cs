using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Controllers;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using BurgerPanelBL;
using Xunit;

namespace Tests.Unit_tests.UI_MVC;

public class AccountControllerTests
{
    private readonly Mock<UserManager> _userManagerMock;
    private readonly Mock<SignInManager<UserClass>> _signInManagerMock;
    private readonly Mock<IRecruitmentManager> _recruitmentManagerMock;
    private readonly Mock<ILogger<HomeController>> _loggerMock;

    public AccountControllerTests()
    {
        // UserManager dependencies
        var userStoreMock = new Mock<IUserStore<UserClass>>();
        var contextAccessorMock = new Mock<IHttpContextAccessor>();
        var dbContextMock = new Mock<BurgerPanelDbContext>();
        var optionsMock = new Mock<IOptions<IdentityOptions>>();
        var passwordHasherMock = new Mock<IPasswordHasher<UserClass>>();
        var lookupNormalizerMock = new Mock<ILookupNormalizer>();
        var errorsMock = new Mock<IdentityErrorDescriber>();
        var servicesMock = new Mock<IServiceProvider>();
        var loggerUserManagerMock = new Mock<ILogger<UserManager<UserClass>>>();

        // SignInManager dependencies
        var claimsFactoryMock = new Mock<IUserClaimsPrincipalFactory<UserClass>>();
        var loggerSignInMock = new Mock<ILogger<SignInManager<UserClass>>>();
        var schemeProviderMock = new Mock<IAuthenticationSchemeProvider>();
        var userConfirmationMock = new Mock<IUserConfirmation<UserClass>>();

        // Initialize mocks
        _userManagerMock = new Mock<UserManager>(
            userStoreMock.Object,
            contextAccessorMock.Object,
            dbContextMock.Object,
            optionsMock.Object,
            passwordHasherMock.Object,
            new List<IUserValidator<UserClass>>(),
            new List<IPasswordValidator<UserClass>>(),
            lookupNormalizerMock.Object,
            errorsMock.Object,
            servicesMock.Object,
            loggerUserManagerMock.Object
        );

        _signInManagerMock = new Mock<SignInManager<UserClass>>(
            _userManagerMock.Object,
            contextAccessorMock.Object,
            claimsFactoryMock.Object,
            optionsMock.Object,
            loggerSignInMock.Object,
            schemeProviderMock.Object,
            userConfirmationMock.Object
        );

        _recruitmentManagerMock = new Mock<IRecruitmentManager>();
        _loggerMock = new Mock<ILogger<HomeController>>();
    }

    #region LoginWithCode Tests
    [Fact]
    public async Task LoginWithCodeAsync_ValidCode_SignsInAndRedirects()
    {
        // Arrange
        var testUser = new UserClass { Id = "testId" };
        _userManagerMock.Setup(um => um.CheckCodeExists("validCode"))
            .ReturnsAsync(testUser);

        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);

        // Act
        var result = await controller.LoginWithCodeAsync("validCode");

        // Assert
        _signInManagerMock.Verify(sm => sm.SignInAsync(testUser, false, null), Times.Once);
        Assert.IsType<RedirectToActionResult>(result);
    }

    [Fact]
    public async Task LoginWithCodeAsync_InvalidCode_ReturnsViewWithError()
    {
        // Arrange
        _userManagerMock.Setup(um => um.CheckCodeExists("invalidCode"))
            .ReturnsAsync((UserClass)null);

        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);

        // Act
        var result = await controller.LoginWithCodeAsync("invalidCode");

        // Assert
        Assert.IsType<ViewResult>(result);
        Assert.True(controller.ModelState.ContainsKey(""));
    }
    #endregion

    #region SignUpPanelLid Tests
    [Fact]
    public void SignUpPanelLid_WithValidUserId_SetsRecruitmentInViewData()
    {
        // Arrange
        var recruitment = new Recruitment();
        _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentWithPanel(It.IsAny<string>()))
            .Returns(recruitment);

        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);

        // Act
        var result = controller.SignUpPanelLid("testUserId");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(recruitment, viewResult.ViewData["Recuitment"]);
    }

    [Fact]
    public void SignUpPanelLid_WithInvalidUserId_DoesNotSetRecruitmentInViewData()
    {
        // Arrange
        _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentWithPanel(It.IsAny<string>()))
            .Returns((Recruitment)null);

        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);

        // Act
        var result = controller.SignUpPanelLid("invalidUserId");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.False(viewResult.ViewData.ContainsKey("Recuitment"));
    }
    #endregion

    #region ExtraVragen Tests
    [Fact]
    public void ExtraVragen_ReturnsQrCodeFile()
    {
        // Arrange
        _userManagerMock.Setup(um => um.GenerateQrCode("test56"))
            .Returns(new byte[100]);

        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);

        // Act
        var result = controller.ExtraVragen();

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal("image/png", fileResult.ContentType);
    }
    #endregion

    #region SignUpWithPanelLid Tests
    [Fact]
    public async Task SignUpWithPanelLid_InvalidModel_ReturnsViewWithModel()
    {
        // Arrange
        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);
        
        controller.ModelState.AddModelError("Test", "Test error");
        var model = new SignupViewModel();

        // Act
        var result = await controller.SignUpWithPanelLid(model);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, viewResult.Model);
    }

    [Fact]
    public async Task SignUpWithPanelLid_ValidModel_RedirectsToExtraVragen()
    {
        // Arrange
        var controller = new AccountController(
            _loggerMock.Object,
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _recruitmentManagerMock.Object);

        var model = new SignupViewModel();

        // Act
        var result = await controller.SignUpWithPanelLid(model);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("ExtraVragen", redirectResult.ActionName);
    }
    #endregion
}