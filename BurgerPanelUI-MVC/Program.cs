using System.Text.Json;
using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDAL.Seeders;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Middleware;
using BurgerPanelUI_MVC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Check whether to connect with Google database or use local one
if (builder.Configuration.GetValue<bool>("UsePostgres"))
{
    var connectionString = builder.Configuration.GetConnectionString("PostgresConnection") ??
                           throw new Exception("No or wrong connection string");
    builder.Services.AddDbContext<BurgerPanelDbContext>(options => options.UseNpgsql(connectionString));
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("BurgerPanelDbContextConnection") ??
                           throw new InvalidOperationException(
                               "Connection string 'BurgerPanelDbContextConnection' not found.");
    builder.Services.AddDbContext<BurgerPanelDbContext>(optionsbuilder =>
        optionsbuilder.UseSqlite(connectionString));
}

builder.Services.AddRazorPages();

builder.Services.AddIdentity<UserClass, Roles>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<BurgerPanelDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddTransient<IEmailSender, MailSender>();
builder.Services.AddSingleton<CloudStorageService>();
builder.Services.AddScoped<DocumentProcessor>();
builder.Services.AddHttpClient("Ollama", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Ollama:BaseUrl"]);
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<double>("Ollama:Timeout"));
});

builder.Services.AddHttpClient("Gemini", client =>
{
    client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<double>("Gemini:Timeout"));
});

builder.Services.AddTransient<TenantMiddleware>();
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<OptionRepository>();
builder.Services.AddScoped<QuestionGroupRepository>();
builder.Services.AddScoped<IRecruitmentRepository, RecruitmentRepository>();
builder.Services.AddScoped<IQuestionGroupRepository, QuestionGroupRepository>();
builder.Services.AddScoped<IRecruitmentManager, RecruitmentManager>();
builder.Services.AddScoped<IUsedQuestionRepository, UsedQuestionRepository>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IPanelManager, PanelManager>();
builder.Services.AddScoped<IPanelRepository, PanelRepository>();
builder.Services.AddScoped<ICodeManager, CodeManager>();
builder.Services.AddScoped<ICodeRepository, CodeRepository>();
builder.Services.AddScoped<IFacilitationManager, FacilitationManager>();
builder.Services.AddScoped<IFaciliationRepository, FacilitationRepository>();
builder.Services.AddScoped<IOrganizationManager, OrganizationManager>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped(typeof(IManager<Option>), typeof(BaseManager<Option, OptionRepository>));
builder.Services.AddScoped(typeof(IManager<QuestionGroup>),
    typeof(BaseManager<QuestionGroup, QuestionGroupRepository>));
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddTransient<OrganizationClass>(p => p.GetRequiredService<TenantContext>().OrganizationClass);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.Name = "Identity.Cookie";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.LoginPath = "/Identity/Account/Login";
    // ReturnUrlParameter requires 
    //using Microsoft.AspNetCore.Authentication.Cookies;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.SlidingExpiration = true;
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Roles>>();
    var context = scope.ServiceProvider.GetRequiredService<BurgerPanelDbContext>();
    var tenantContext = scope.ServiceProvider.GetRequiredService<ITenantContext>();
    
    var contactPerson = new UserClass
    {
        UserName = "admin@default.com",
        Email = "admin@default.com",
        TenantId = "default" 
    };
    await userManager.CreateAsync(contactPerson, "Default_123!");

    var organization = new OrganizationClass
    {
        TenantId = "default",
        Name = "Default Tenant",
        ContactPersoonId = contactPerson.Id 
    };
    tenantContext.OrganizationClass = organization;

    context.Organizations.Add(organization);
    await context.SaveChangesAsync();

    if (context.CreateDatabase(dropDatabase: true))
    {
        var userSeeder = new UserSeeder(userManager, roleManager);
        await userSeeder.SeedAsync();
        
        var dataSeeder = new DataSeeder(context);
        dataSeeder.Seed();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    var tenantContext = context.RequestServices.GetRequiredService<ITenantContext>();
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    
    var host = context.Request.Host.Host;
    var subdomain = host.Contains('.') ? host.Split('.')[0] : "default";
    
    if (subdomain == "localhost")
    {
        subdomain = "default";
    }

    using var scope = context.RequestServices.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<BurgerPanelDbContext>();
    
    var allOrgs = await dbContext.Organizations.ToListAsync();
    logger.LogInformation($"Available organizations: {string.Join(", ", allOrgs.Select(o => $"{o.TenantId}:{o.Name}"))}");
    
    var organization = await dbContext.Organizations
        .FirstOrDefaultAsync(o => o.TenantId.ToLower() == subdomain.ToLower());

    if (organization == null)
    {
        logger.LogWarning($"Organization not found for tenant ID: {subdomain}. Attempting to use Default Tenant by name.");
        organization = await dbContext.Organizations
            .FirstOrDefaultAsync(o => o.Name == "Default Tenant");
            
        if (organization == null)
        {
            logger.LogError("Cannot find any suitable organization for this request.");
            organization = allOrgs.FirstOrDefault();
            
            if (organization != null)
            {
                logger.LogInformation($"Using first available organization: {organization.TenantId}:{organization.Name}");
            }
            else
            {
                // If there are no organizations at all, create a default one
                logger.LogError("No organizations found in database. Creating default organization...");
                organization = new OrganizationClass
                {
                    TenantId = "default", 
                    Name = "Default Tenant",
                };
                
                // If you're creating a new organization here, you should add it to the database
                dbContext.Organizations.Add(organization);
                await dbContext.SaveChangesAsync();
            }
        }
    }

    if (organization != null)
    {
        tenantContext.OrganizationClass = organization;
        logger.LogInformation($"Using organization: {organization.TenantId}:{organization.Name}");
    }
    else
    {
        throw new Exception("Could not determine organization for request");
    }
    
    await next();
});

app.UseMiddleware<TenantMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();

public partial class Program
{
}