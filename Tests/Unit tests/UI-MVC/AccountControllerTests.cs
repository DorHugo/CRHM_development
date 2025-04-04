using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Controllers.api;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Tests
{
    public class AccountsControllerTests
    {
        private readonly Mock<ICodeManager> _codeManagerMock;
        private readonly AccountsController _controller;
        private readonly Mock<IQuestionGroupManager> _questionGroupManagerMock;
        private readonly Mock<IRecruitmentManager> _recruitmentManagerMock;
        private readonly Mock<UserManager> _userManagerMock;

        public AccountsControllerTests()
        {
            _codeManagerMock = new Mock<ICodeManager>();
            _questionGroupManagerMock = new Mock<IQuestionGroupManager>();
            _recruitmentManagerMock = new Mock<IRecruitmentManager>();
            // For UserManager we create a mock using its IUserStore dependency.
            var userStoreMock = new Mock<IUserStore<UserClass>>();
            _userManagerMock = GetMockUserManager();

            _controller = new AccountsController(
                _recruitmentManagerMock.Object,
                _questionGroupManagerMock.Object,
                _userManagerMock.Object,
                _codeManagerMock.Object);

            // Set up a fake UrlHelper to support Url.Action calls.
            var urlHelperMock = new Mock<IUrlHelper>();
            urlHelperMock.Setup(u => u.Action(It.IsAny<UrlActionContext>()))
                .Returns((UrlActionContext ctx) => $"/dummy/{ctx.Action}");
            _controller.Url = urlHelperMock.Object;

            // Setup ControllerContext to supply a Request.Scheme.
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Request = { Scheme = "http" } }
            };
        }

        #region GET LoginWithCode (View) Test

        [Fact]
        public void Get_LoginWithCode_ReturnsView()
        {
            // Act
            var result = _controller.LoginWithCode();

            // Assert: view is returned.
            Assert.IsType<ViewResult>(result);
        }

        #endregion

        #region GetExtraQuestions Tests

        [Fact]
        public async Task GetExtraQuestions_InvalidGuid_ReturnsBadRequest()
        {
            // Arrange
            var invalidGuid = "not-a-guid";

            // Act
            var result = await _controller.GetExtraQuestions(invalidGuid);

            // Assert: should return BadRequest.
            Assert.IsType<BadRequestResult>(result);
        }

        #endregion

        private Mock<UserManager> GetMockUserManager()
        {
            // Create mocks for dependencies
            var storeMock = new Mock<IUserStore<UserClass>>();
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            // Use an in-memory database for testing the DbContext
            var dbOptions = new DbContextOptionsBuilder<BurgerPanelDbContext>()
                .UseSqlite("TestDatabase")
                .Options;
            var dbContext = new BurgerPanelDbContext(dbOptions);

            var optionsMock = new Mock<IOptions<IdentityOptions>>();
            optionsMock.Setup(o => o.Value).Returns(new IdentityOptions());

            var passwordHasherMock = new Mock<IPasswordHasher<UserClass>>();

            // Use arrays so that the types match IEnumerable<T>
            var userValidators = new IUserValidator<UserClass>[0];
            var passwordValidators = new IPasswordValidator<UserClass>[0];

            var keyNormalizerMock = new Mock<ILookupNormalizer>();
            var errorDescriber = new IdentityErrorDescriber();
            var serviceProviderMock = new Mock<IServiceProvider>();
            var loggerMock = new Mock<ILogger<UserManager<UserClass>>>();

            // Create the mock for your custom UserManager.
            // Note that we pass exactly the types expected by the constructor.
            var userManagerMock = new Mock<UserManager>(
                storeMock.Object,
                httpContextAccessorMock.Object,
                dbContext,
                optionsMock.Object,
                passwordHasherMock.Object,
                userValidators, // IEnumerable<IUserValidator<UserClass>>
                passwordValidators, // IEnumerable<IPasswordValidator<UserClass>>
                keyNormalizerMock.Object,
                errorDescriber,
                serviceProviderMock.Object,
                loggerMock.Object)
            {
                // Optionally, enable CallBase if you want the real implementation to be used.
                CallBase = true
            };

            return userManagerMock;
        }


        #region LoginWithCode Tests

        [Fact]
        public async Task LoginWithCode_HappyPath_ReturnsJsonWithRedirectUrl()
        {
            // Arrange: valid recruitment and a code that is not signed up.
            var testCode = "validCode";
            var recruitment = Task.FromResult(new Recruitment
            {
                RecruitmentId = Guid.NewGuid(),
                Gemeente = "TestGemeente",
                Panel = new PanelClass { Topic = "TestTopic" }
            });
            _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentFromCode(testCode))
                .Returns(recruitment);
            var codeEntity = new Code { Value = testCode, SignedUp = false };
            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(testCode))
                .ReturnsAsync(codeEntity);

            // Act
            var result = await _controller.LoginWithCode(testCode);

            // Assert: expecting a JsonResult with a RedirectUrl property.
            var jsonResult = Assert.IsType<JsonResult>(result);
            dynamic data = jsonResult.Value;
            Assert.NotNull(data.RedirectUrl);
        }

        [Fact]
        public async Task LoginWithCode_CodeAlreadySignedUp_ReturnsForbid()
        {
            // Arrange: code already signed up.
            var testCode = "signedUpCode";
            var recruitment = Task.FromResult(new Recruitment
            {
                RecruitmentId = Guid.NewGuid(),
                Gemeente = "TestGemeente",
                Panel = new PanelClass { Topic = "TestTopic" }
            });
            _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentFromCode(testCode))
                .Returns(recruitment);
            var codeEntity = new Code { Value = testCode, SignedUp = true };
            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(testCode))
                .ReturnsAsync(codeEntity);

            // Act
            var result = await _controller.LoginWithCode(testCode);

            // Assert: should return a ForbidResult.
            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task LoginWithCode_RecruitmentNotFound_ReturnsNotFound()
        {
            // Arrange: recruitment is null.
            var testCode = "invalidCode";
            _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentFromCode(testCode))
                .Returns(Task.FromResult<Recruitment>(null));
            var codeEntity = new Code { Value = testCode, SignedUp = false };
            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(testCode))
                .ReturnsAsync(codeEntity);

            // Act
            var result = await _controller.LoginWithCode(testCode);

            // Assert: should return a NotFoundObjectResult.
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            dynamic data = notFoundResult.Value;
            Assert.Equal("InvalidCode", data.Type);
        }

        [Fact]
        public async Task LoginWithCode_ExceptionThrown_ReturnsOkWithRedirectUrl()
        {
            // Arrange: simulate an exception in recruitment manager.
            var testCode = "exceptionCode";
            _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentFromCode(testCode))
                .Throws(new Exception("Test exception"));
            // CodeManager setup can return null (won't be used).
            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(testCode))
                .ReturnsAsync((Code)null);

            // Act
            var result = await _controller.LoginWithCode(testCode);

            // Assert: should return an OkObjectResult with a redirectUrl.
            var okResult = Assert.IsType<OkObjectResult>(result);
            dynamic data = okResult.Value;
            Assert.NotNull(data.redirectUrl);
        }

        #endregion

        #region SignUpPanelLid Tests

        [Fact]
        public async Task SignUpPanelLid_RecruitmentNotFound_ReturnsViewWithNullModel()
        {
            // Arrange: recruitment is null.
            var testCode = "noRecruitment";
            _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentFromCode(testCode))
                .ReturnsAsync((Recruitment)null);

            // Act
            var result = await _controller.SignUpPanelLid(testCode);

            // Assert: view is returned with a null model.
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Null(viewResult.Model);
        }

        [Fact]
        public async Task SignUpPanelLid_RecruitmentFound_ReturnsViewWithLogInDto()
        {
            // Arrange: recruitment exists.
            var testCode = "withRecruitment";
            var recruitment = new Recruitment
            {
                RecruitmentId = Guid.NewGuid(),
                Gemeente = "TestGemeente",
                Panel = new PanelClass { Topic = "TestTopic" }
            };
            _recruitmentManagerMock.Setup(rm => rm.GetRecruitmentFromCode(testCode))
                .ReturnsAsync(recruitment);

            // Act
            var result = await _controller.SignUpPanelLid(testCode);

            // Assert: view is returned with a LogInDto as the model.
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<LogInDto>(viewResult.Model);
            Assert.Equal(testCode, model.Code);
            Assert.Equal(recruitment.RecruitmentId.ToString(), model.recruitmentId);
            Assert.Equal(recruitment.Gemeente, model.Gemeente);
            Assert.Equal(recruitment.Panel.Topic, model.PanelTopic);
        }

        #endregion

        #region AanmakenUser Tests

        [Fact]
        public async Task AanmakenUser_InvalidModel_ReturnsBadRequest()
        {
            // Arrange: add a model error.
            _controller.ModelState.AddModelError("error", "Model is invalid");
            var dto = new GegevensDto();

            // Act
            var result = await _controller.AanmakenUser(dto);

            // Assert: expect a BadRequest with message.
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Model is not valid", badRequest.Value);
        }

        [Fact]
        public async Task AanmakenUser_MeedoenFalse_ReturnsOk()
        {
            // Arrange: dto. Meedoen is false.
            var dto = new GegevensDto
            {
                Meedoen = false,
                Code = "someCode"
            };

            // Act
            var result = await _controller.AanmakenUser(dto);

            // Assert: expect Ok.
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task AanmakenUser_CodeNotFound_ReturnsBadRequest()
        {
            // Arrange: simulate code not found.
            var dto = new GegevensDto
            {
                Meedoen = true,
                Code = "codeNotFound"
            };

            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(dto.Code))
                .ReturnsAsync((Code)null);

            // Act
            var result = await _controller.AanmakenUser(dto);

            // Assert: expect BadRequest.
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task AanmakenUser_UserCreationFails_ReturnsBadRequestWithErrors()
        {
            // Arrange: simulate failure during user creation.
            var dto = new GegevensDto
            {
                Meedoen = true,
                Code = "validCode",
                Voornaam = "John",
                Achternaam = "Doe",
                Email = "john@example.com",
                Geboortedatum = "2000-01-01",
                ExtraQuestionsAntwoorden = new List<ExtraQuestionAnswerDto>
                {
                    new()
                    {
                        QuestionId = Guid.NewGuid().ToString(),
                        OptionId = Guid.NewGuid().ToString()
                    }
                }
            };

            var codeEntity = new Code { Value = dto.Code, SignedUp = false };
            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(dto.Code))
                .ReturnsAsync(codeEntity);

            // Simulate user creation failure.
            var identityResult = IdentityResult.Failed(new IdentityError { Description = "Creation failed" });
            _userManagerMock.Setup(um => um.CreateAsync(It.IsAny<UserClass>(), It.IsAny<string>()))
                .ReturnsAsync(identityResult);

            // Act
            var result = await _controller.AanmakenUser(dto);

            // Assert: expect BadRequest with error message.
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Creation failed", badRequest.Value.ToString());
        }

        [Fact]
        public async Task AanmakenUser_UserCreationSucceeds_ReturnsOk()
        {
            // Arrange: simulate successful user creation.
            var dto = new GegevensDto
            {
                Meedoen = true,
                Code = "validCode",
                Voornaam = "Jane",
                Achternaam = "Doe",
                Email = "jane@example.com",
                Geboortedatum = "1990-05-15",
                ExtraQuestionsAntwoorden = new List<ExtraQuestionAnswerDto>
                {
                    new()
                    {
                        QuestionId = Guid.NewGuid().ToString(),
                        OptionId = Guid.NewGuid().ToString()
                    }
                }
            };

            var codeEntity = new Code { Value = dto.Code, SignedUp = false };
            _codeManagerMock.Setup(cm => cm.GetCodeByCodeString(dto.Code))
                .ReturnsAsync(codeEntity);

            var successResult = IdentityResult.Success;
            _userManagerMock.Setup(um => um.CreateAsync(It.IsAny<UserClass>(), It.IsAny<string>()))
                .ReturnsAsync(successResult);

            // Setup FindByNameAsync to return a user.
            _userManagerMock.Setup(um => um.FindByNameAsync($"{dto.Voornaam} {dto.Achternaam}"))
                .ReturnsAsync(new UserClass { UserName = $"{dto.Voornaam} {dto.Achternaam}" });

            // Act
            var result = await _controller.AanmakenUser(dto);

            // Assert: expect Ok.
            Assert.IsType<OkResult>(result);
            // Verify that ChangeAsync was called to update the code.
            _codeManagerMock.Verify(cm => cm.ChangeAsync(It.Is<Code>(c => c.SignedUp)), Times.Once);
            // Verify that answers were added via the question group manager.
            _questionGroupManagerMock.Verify(qgm => qgm.AddAnswersTooExtraQuestion(
                It.IsAny<UserClass>(),
                It.IsAny<Dictionary<string, string>>()), Times.Once);
        }

        #endregion
    }
}