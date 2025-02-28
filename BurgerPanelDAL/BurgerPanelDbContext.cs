using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class BurgerPanelDbContext : IdentityDbContext<User>
{
    public BurgerPanelDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Roles> Roles { get; set; }
    
}