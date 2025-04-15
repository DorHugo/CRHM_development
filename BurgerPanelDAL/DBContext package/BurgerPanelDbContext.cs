using System.Linq.Expressions;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace BurgerPanelDAL.DBContext_package;

public class BurgerPanelDbContext : IdentityDbContext<UserClass>
{
    public BurgerPanelDbContext(DbContextOptions options, ITenantContext tenantContext) : base(options)
    {
        TenantContext = tenantContext;
    }

    public DbSet<OrganizationClass> Organizations { get; set; }
    public DbSet<UserClass> Users { get; set; }
    public DbSet<Roles> Roles { get; set; }
    public DbSet<Code> Codes { get; set; }
    public DbSet<Recruitment> Recruitments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<UsedQuestion> UsedQuestions { get; set; }
    public DbSet<UsedOption> UsedOptions { get; set; }
    public DbSet<QuestionGroup> QuestionGroups { get; set; }
    public DbSet<Phase> Phases { get; set; }
    public DbSet<Draw> Draws { get; set; }
    
    public DbSet<Document> Documents { get; set; }
    public DbSet<PanelClass> Panels { get; set; }
    public DbSet<PanelParticipant> PanelParticipants { get; set; }

    public DbSet<Option> Options { get; set; }
    public DbSet<Facilitation> Facilitations { get; set; }

    public ITenantContext TenantContext;

    public bool CreateDatabase(bool dropDatabase = false)
    {
        if (dropDatabase)
            Database.EnsureDeleted();

        return Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<QuestionGroup>(entity =>
        {
            entity.HasQueryFilter(qg => qg.TenantId == TenantContext.TenantId);
            entity.Property(qg => qg.TenantId)
                .HasValueGenerator<TenantIdValueGenerator>()
                .IsRequired();
        });
        
        var tenantedEntities = builder.Model.GetEntityTypes()
            .Where(e => typeof(ITenanted).IsAssignableFrom(e.ClrType));
    
        foreach (var entity in tenantedEntities)
        {
            var parameter = Expression.Parameter(entity.ClrType, "e");
            var tenantIdProperty = Expression.Property(parameter, nameof(ITenanted.TenantId));
            var tenantIdValue = Expression.Constant(TenantContext.TenantId);
            var body = Expression.Equal(tenantIdProperty, tenantIdValue);
            var lambda = Expression.Lambda(body, parameter);

            builder.Entity(entity.ClrType)
                .HasQueryFilter(lambda)
                .Property(nameof(ITenanted.TenantId))
                .HasValueGenerator<TenantIdValueGenerator>();
        }

        base.OnModelCreating(builder);
        
        builder.Entity<PanelClass>(entity =>
        {
            entity.HasKey(p => p.PanelId);

            entity.HasOne(p => p.CurrentPhase)
                .WithMany()
                .HasForeignKey("CurrentPhaseId") 
                .OnDelete(DeleteBehavior.Restrict) 
                .IsRequired(false); 

            entity.HasMany(p => p.Phases)
                .WithOne() 
                .HasForeignKey("PanelId") 
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Phase>(entity =>
        {
            entity.HasKey(ph => ph.PhaseId);

            entity.HasOne<PanelClass>() 
                .WithMany(p => p.Phases)
                .HasForeignKey("PanelId") 
                .OnDelete(DeleteBehavior.Cascade); 
        });

        builder.Entity<OrganizationUser>().Property<Guid>("fkOrganizationId");
        builder.Entity<OrganizationUser>().Property<string>("fkUserId");

        builder.Entity<PanelParticipant>()
            .HasKey("UserId", "PanelId");

        builder.Entity<PanelParticipant>()
            .Property(pp => pp.IsAnonymous)
            .IsRequired();

        builder.Entity<OrganizationUser>().HasKey("fkOrganizationId", "fkUserId");

        builder.Entity<OrganizationUser>()
            .HasOne(ou => ou.Organization)
            .WithMany(o => o.OrganizationUsers)
            .HasForeignKey("fkOrganizationId");

        builder.Entity<OrganizationUser>()
            .HasOne(ou => ou.User)
            .WithOne(u => u.Organization)
            .HasForeignKey<OrganizationUser>("fkUserId");

        builder.Entity<Roles>()
            .HasDiscriminator<string>("RoleType")
            .HasValue<AdminRole>("Admin")
            .HasValue<BurgerRole>("Burger")
            .HasValue<PanelLidRole>("PanelLid")
            .HasValue<OrganisatieRole>("Organisatie");

        builder.Entity<UserClass>()
            .HasOne(u => u.Roles)
            .WithMany()
            .HasForeignKey("RoleId");

        builder.Entity<PanelLidRole>().HasIndex(p => p.UniqueCode).IsUnique();

        builder.Entity<QuestionGroup>()
            .HasOne(qg => qg.Recruitment)
            .WithMany(qg => qg.DefaultQuestions)
            .HasForeignKey(r => r.RecruitmentId);

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.QuestionGroup)
            .WithMany()
            .HasForeignKey(uq => uq.QuestionGroupId);

        builder.Entity<UsedOption>()
            .HasOne(uq => uq.Option)
            .WithMany()
            .HasForeignKey(uq => uq.OptionId);

        builder.Entity<Question>()
            .HasOne(q => q.QuestionGroup)
            .WithMany(qg => qg.Questions)
            .HasForeignKey(q => q.QuestionGroupId);

        builder.Entity<Option>()
            .HasOne(q => q.Question)
            .WithMany(op => op.Options)
            .HasForeignKey(q => q.QuestionId);

        builder.Entity<QuestionGroup>()
            .HasOne(qg => qg.Recruitment)
            .WithMany(r => r.DefaultQuestions)
            .HasForeignKey(qg => qg.RecruitmentId);
        
        builder.Entity<Code>()
            .HasKey(c => c.Value);
        
        builder.Entity<Code>()
            .HasOne(c => c.Group)
            .WithMany(g => g.Codes);
        
        builder.Entity<Question>()
            .Ignore(q => q.Choices);

        builder.Entity<Facilitation>()
            .HasOne(f => f.Organization)
            .WithMany(o => o.Facilitations)
            .HasForeignKey(f => f.OrganizationId);
        
        builder.Entity<Facilitation>()
            .HasOne(f => f.Panel)
            .WithMany(o => o.Facilitations)
            .HasForeignKey(f => f.PanelId);
        
        builder.Entity<Facilitation>()
            .Property(f => f.Meeting)
            .HasConversion<string>();

        builder.Entity<OrganizationClass>()
            .HasOne(o => o.ContactPersoon)
            .WithMany()
            .HasForeignKey(o => o.ContactPersoonId);

        
        
        builder.SharedTypeEntity<Dictionary<Guid, Option>>("QuestionChoice", entity =>
        {
            entity.ToTable("QuestionChoices");
            
            entity.Property<Guid>("QuestionId");
            entity.Property<Guid>("OptionId");
            entity.HasKey("QuestionId", "OptionId");
            
            entity.HasOne<Question>()
                .WithMany()
                .HasForeignKey("QuestionId")
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne<Option>()
                .WithMany()
                .HasForeignKey("OptionId")
                .OnDelete(DeleteBehavior.Cascade);
            
        });
    }
}

public class TenantIdValueGenerator : ValueGenerator<string>
{
    public override string Next(EntityEntry entry)
    {
        if (entry.Entity is ITenanted tenantedEntity 
            && entry.Context is BurgerPanelDbContext dbContext 
            && dbContext.TenantContext.TenantId != null)
        {
            return dbContext.TenantContext.TenantId;
        }
        throw new InvalidOperationException("TenantId kon niet worden toegewezen.");
    }

    public override bool GeneratesTemporaryValues => false;
}