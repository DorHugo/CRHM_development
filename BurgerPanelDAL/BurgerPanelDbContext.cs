using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class BurgerPanelDbContext : DbContext
{
    public BurgerPanelDbContext(DbContextOptions options) : base(options)
    {
    }
    
    DbSet<User> Users { get; set; }
    
    
}