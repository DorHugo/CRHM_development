using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BurgerPanelBL;
using BurgerPanelDAL;
using BurgerPanelDAL.Seeders;
using BurgerPanelDomain.User;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Haal de connection string uit de omgevingsvariabele
var connectionString = Environment.GetEnvironmentVariable("ConnectionDB") ??
                       throw new Exception("Connection string not found in environment variables");

// Voeg DbContext toe voor PostgreSQL
builder.Services.AddDbContext<BurgerPanelDbContext>(options => options.UseNpgsql(connectionString));

// Voeg Identity toe voor de gebruikersauthenticatie
builder.Services.AddIdentity<UserClass, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<BurgerPanelDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<IAppSettings>(builder.Configuration.GetSection("AppSettings"));

builder.Services.AddScoped<UserManager>();

var app = builder.Build();

// Code om database aan te maken, rollen en gebruikers in te vullen (seeding)
using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetService<BurgerPanelDbContext>();
    var userManager = scope.ServiceProvider.GetService<UserManager<UserClass>>();
    var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
    const bool dropDatabase = true;
    
    if (dropDatabase)
        appDbContext.Database.EnsureDeleted();

    var isDbCreated = appDbContext.Database.EnsureCreated(); // Code First-trigger
    if (isDbCreated)
    {
        var userSeeder = new UserSeeder(userManager, roleManager);
        await userSeeder.SeedAsync();
        var dataSeeder = new DataSeeder(appDbContext);
        dataSeeder.Seed();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
