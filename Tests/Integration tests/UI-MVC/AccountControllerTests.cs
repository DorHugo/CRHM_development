using BurgerPanelBL;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Controllers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Tests.Integration_tests.UI_MVC;

//TODO fix integration tests
public class AccountControllerTests : IAsyncLifetime
{
    private const string ConnectionString = "Data Source=TestDB.sqlite";
    private AccountController _controller;
    private BurgerPanelDbContext _dbContext;
    private RoleManager<IdentityRole> _roleManager;
    private SignInManager<UserClass> _signInManager;
    private UserManager _userManager;

    public async Task InitializeAsync()
    {
        // 1. Service Collection
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();
        services.AddDbContext<BurgerPanelDbContext>(options =>
            options.UseSqlite(ConnectionString));
        services.AddIdentityCore<UserClass>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<BurgerPanelDbContext>();

        var serviceProvider = services.BuildServiceProvider();

        // 2. Database Setup
        _dbContext = serviceProvider.GetRequiredService<BurgerPanelDbContext>();
        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.Database.EnsureCreatedAsync();

        // 3. HttpContext Setup
        var httpContext = new DefaultHttpContext
        {
            RequestServices = serviceProvider
        };
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("localhost");

        // 4. Identity Services
        _userManager = serviceProvider.GetRequiredService<UserManager>();
        _roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // 5. SignInManager
        _signInManager = new SignInManager<UserClass>(
            _userManager,
            new HttpContextAccessor { HttpContext = httpContext },
            serviceProvider.GetRequiredService<IUserClaimsPrincipalFactory<UserClass>>(),
            serviceProvider.GetRequiredService<IOptions<IdentityOptions>>(),
            serviceProvider.GetRequiredService<ILogger<SignInManager<UserClass>>>(),
            serviceProvider.GetRequiredService<IAuthenticationSchemeProvider>(),
            serviceProvider.GetRequiredService<IUserConfirmation<UserClass>>()
        );

        var emailSender = serviceProvider.GetRequiredService<MailSender>();

        // 6. Controller
        _controller = new AccountController(
            serviceProvider.GetRequiredService<ILogger<HomeController>>(),
            _userManager,
            _signInManager,
            new RecruitmentManager(new RecruitmentRepository(_dbContext, _userManager), _userManager, emailSender))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };

        _userManager = new UserManager(
            new UserStore<UserClass>(_dbContext),
            new HttpContextAccessor { HttpContext = httpContext },
            _dbContext,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<UserClass>(),
            new List<IUserValidator<UserClass>> { new UserValidator<UserClass>() },
            new List<IPasswordValidator<UserClass>> { new PasswordValidator<UserClass>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            serviceProvider,
            new LoggerFactory().CreateLogger<UserManager<UserClass>>()
        );
    }

    public async Task DisposeAsync()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task LoginWithCodeAsync_ValidCode_Redirects()
    {
        // Arrange
        await _roleManager.CreateAsync(new IdentityRole("PanelLid"));

        var user = new UserClass
        {
            UserName = "TestUser",
            Email = "test@example.com",
            EmailConfirmed = true,
        };
        var role = new PanelLidRole("123");
        user.Roles = role;
        await _roleManager.CreateAsync(role);

        await _userManager.CreateAsync(user, "Test_123!");
        await _userManager.AddToRoleAsync(user, "PanelLid");

        // Act
        var result = await _controller.LoginWithCodeAsync("123");

        // Assert
        Assert.IsType<RedirectToActionResult>(result);
    }
}