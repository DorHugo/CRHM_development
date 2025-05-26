using System.Linq.Expressions;
using BurgerPanelDomain;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace BurgerPanelDAL.DBContext_package;

public class BurgerPanelDbContext(DbContextOptions options, TenantContext tenantContext)
    : IdentityDbContext<UserClass>(options)
{
    public DbSet<OrganizationClass> Organizations { get; set; }
    
    public DbSet<OrganizationQuestion> OrganizationQuestions { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<UserClass> Users { get; set; }
    public DbSet<Roles> Roles { get; set; }
    public DbSet<Code> Codes { get; set; }
    public DbSet<Recruitment> Recruitments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<UsedQuestion> UsedQuestions { get; set; }
    public DbSet<QuestionGroup> QuestionGroups { get; set; }
    public DbSet<Announcement> Announcements { get; set; }
    
    public DbSet<Phase> Phases { get; set; }
    public DbSet<Enquete> Enquetes { get; set; }
    public DbSet<WebTextStorage> WebTextStorages { get; set; }
    public DbSet<PanelPhase> PanelPhases { get; set; }
    public DbSet<PhaseToDoItems> PhaseToDoItems { get; set; }
    public DbSet<TimeLine> TimeLines { get; set; }
    public DbSet<OrganizationOption> OrganizationOptions { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<PanelClass> Panels { get; set; }
    public DbSet<PanelParticipant> PanelParticipants { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }

    public DbSet<Vote> Votes { get; set; }
    public DbSet<OrganizationAnswerQuestion> OrganizationAnswerQuestions { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<Facilitation> Facilitations { get; set; }

    public string TenantId => tenantContext.Tenant.Id;

    public bool CreateDatabase(bool dropDatabase = false)
    {
        if (dropDatabase)
            Database.EnsureDeleted();

        return Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var tenantedModels = builder.Model.GetEntityTypes()
                .Where(entity => typeof(ITenanted).IsAssignableFrom(entity.ClrType))
            ;

        foreach (var tenantedModel in tenantedModels)
        {
            builder.Entity(tenantedModel.ClrType)
                .HasQueryFilter<ITenanted>(e => e.TenantId == TenantId)
                .HasIndex(nameof(ITenanted.TenantId))
                ;
            builder.Entity(tenantedModel.ClrType)
                .Property(nameof(ITenanted.TenantId))
                .IsRequired()
                .HasValueGenerator<TenantIdValueGenerator>()
                ;
        }


        builder.ApplyConfigurationsFromAssembly(typeof(BurgerPanelDbContext).Assembly);

        // builder.Entity<HealingPod>().HasQueryFilter(e => e.TenantId == TenantId);
        // builder.Entity<PokemonAdmission>().HasQueryFilter(e => e.TenantId == TenantId);

        base.OnModelCreating(builder);
        
        builder.Entity<OrganizationClass>(entity =>
        {
            // Configure primary key
            entity.HasKey(o => o.OrganizationId);

            // Configure QuestionsAndAnswers relationship
            entity.HasMany(o => o.QuestionsAndAnswers)
                .WithOne(a => a.Organization)
                .HasForeignKey("OrganizationId")  // Shadow property
                .IsRequired();
        });


        builder.Entity<TimeLine>().HasKey(td => td.TimeLineId);
        builder.Entity<TimeLine>().Property<Guid>("PanelId");
        builder.Entity<TimeLine>().Property<Guid?>("DocumentId");
        builder.Entity<TimeLine>().Property<Guid?>("PhaseId");
        builder.Entity<TimeLine>().Property<Guid?>("PhasePanelId");
        builder.Entity<TimeLine>().Property<Guid?>("FacilitationId");

        builder.Entity<WebTextStorage>().HasKey(td => td.WebTextStorageId);
        

        builder.Entity<TimeLine>().HasOne(td => td.Panel)
            .WithMany()
            .HasForeignKey("PanelId");
        
        builder.Entity<TimeLine>().HasOne(td => td.Document)
            .WithMany()
            .HasForeignKey("DocumentId")
            .IsRequired(false);

        builder.Entity<TimeLine>().HasOne(td => td.PanelPhase)
            .WithMany()
            .HasForeignKey("PhaseId","PhasePanelId")
            .IsRequired(false);

        builder.Entity<TimeLine>().HasOne(td => td.Facilitation)
            .WithMany()
            .HasForeignKey("FacilitationId")
            .IsRequired(false);

        builder.Entity<Announcement>().HasKey(an => an.AnnouncementId);
        builder.Entity<Announcement>().Property<Guid>("PanelId");

        builder.Entity<Announcement>().HasOne(td => td.Panel)
            .WithMany()
            .HasForeignKey("PanelId");
        
        builder.Entity<OrganizationAnswerQuestion>(entity =>
        {
            // Configure composite primary key using shadow properties
            entity.HasKey("QuestionId", "OrganizationId");

            // Configure Question relationship
            entity.HasOne(a => a.Question)
                .WithMany()
                .HasForeignKey("QuestionId")
                .IsRequired();

            // Configure Option relationship
            entity.HasOne(a => a.Option)
                .WithMany()
                .HasForeignKey("OptionId")
                .IsRequired(false);

        });
        
        builder.Entity<PanelPhase>(builder =>
        {
            builder.Property<Guid>("PanelId");
            builder.Property<Guid>("PhaseId");
            builder.HasKey("PanelId", "PhaseId");

            builder.HasOne(pp => pp.Panel)
                .WithMany(p => p.Phases)
                .HasForeignKey("PanelId");

            builder.HasOne(pp => pp.Phase)
                .WithMany(p => p.Panels)
                .HasForeignKey("PhaseId");
        });

    

        
        builder.Entity<Option>(opt =>
        {
            opt.ToTable("Options");
            opt.HasKey(o => o.OptionId);
        
            opt.Property(o => o.OptionText)
                .IsRequired(false)
                .HasMaxLength(500);

            opt.Property(o => o.Order)
                .HasColumnName("OrderIndex")
                .IsRequired(false); 
        });
        
        builder.Entity<OrganizationOption>(oo =>
        {
            oo.ToTable("OrganizationOptions");

            oo
                .HasOne<OrganizationQuestion>()                    
                .WithMany(q => q.Options)                          
                .HasForeignKey("OrganizationQuestionId")           
                .OnDelete(DeleteBehavior.Cascade);

            oo.Property(o => o.Weight)
                .IsRequired(false);
        });
        
        builder.Entity<OrganizationQuestion>(q =>
        {
            q.ToTable("OrganizationQuestions");
            q.HasKey(x => x.Id);

            q.Property(x => x.QuestionText)
                .IsRequired()
                .HasMaxLength(1000);

            q.HasMany(x => x.Options)
                .WithOne()                                        
                .HasForeignKey("OrganizationQuestionId");
        });
        
        // Configureer PanelClass
        builder.Entity<PanelClass>(entity =>
        {
            // Primary key
            entity.HasKey(p => p.PanelId);
            
            
            
            entity.HasOne(p => p.Enquete)
                .WithOne()
                .HasForeignKey<Enquete>("PanelId")
                .IsRequired(false);
        });
        
        builder.Entity<Enquete>()
            .HasKey(e => e.EnqueteId);

        builder.Entity<Enquete>()
            .HasMany(q => q.Questions)
            .WithOne(q => q.Enquete)
            .HasForeignKey("EnqueteId")
            .IsRequired(false);
        
        builder.Entity<Enquete>()
            .Property<Guid>("PanelId");
        
        // Configureer Phase
        builder.Entity<Phase>(entity =>
        {
            // Primary key
            entity.HasKey(ph => ph.PhaseId);
            
        });
        builder.Entity<PhaseToDoItems>(entity =>
        {
            // Define shadow properties for the composite foreign key
            entity.Property<Guid>("PanelId");
            entity.Property<Guid>("PhaseId");
            entity.Property<Guid>("ToDoItemsId");

            // Set composite primary key
            entity.HasKey("PanelId", "PhaseId", "ToDoItemsId");

            // Configure relationship with PanelPhase
            entity.HasOne(e => e.PanelPhase)
                .WithMany(p => p.PhaseToDoItems)
                .HasForeignKey("PanelId", "PhaseId"); // Reference both parts of the composite key

            // If there's a relationship with ToDoItems, configure it here
            entity.HasOne(e => e.ToDoItems)
                .WithMany()
                .HasForeignKey("ToDoItemsId");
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

        builder.Entity<UsedQuestion>()
            .Property<Guid>("QuestionId");

        builder.Entity<UsedQuestion>()
            .Property<Guid>("OptionId");

        builder.Entity<UsedQuestion>()
            .HasKey("UsedQuestionId", "QuestionId", "OptionId");

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.Question)
            .WithMany()
            .HasForeignKey("QuestionId");

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.QuestionGroup)
            .WithMany()
            .IsRequired(false)
            .HasForeignKey("QuestionGroupId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UsedQuestion>()
            .HasOne(uq => uq.Option)
            .WithMany()
            .HasForeignKey("OptionId");
        
        builder.Entity<UsedQuestion>()
            .HasOne(os => os.User)
            .WithMany()
            .HasForeignKey("UserId")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
        

        builder.Entity<Question>()
            .HasOne(q => q.QuestionGroup)
            .WithMany(qg => qg.Questions)
            .HasForeignKey(q => q.QuestionGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Option>()
            .HasOne(q => q.Question)
            .WithMany(op => op.Options)
            .HasForeignKey(q => q.QuestionId);

        builder.Entity<QuestionGroup>(entity =>
        {
            entity.HasKey(qg => qg.QuestionGroupId);
    
            entity.HasOne(qg => qg.Recruitment)
                .WithMany(r => r.DefaultQuestionsGroups)
                .HasForeignKey(qg => qg.RecruitmentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        builder.Entity<Recruitment>(entity =>
        {
            entity.HasKey(r => r.RecruitmentId);
    
            entity.HasOne(r => r.ExtraQuestions)
                .WithOne() 
                .HasForeignKey<QuestionGroup>("ExtraQuestionsRecruitmentId") 
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });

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

public static class QueryFilterExtensions
{
    public static EntityTypeBuilder HasQueryFilter<TInterface>(this EntityTypeBuilder entityTypeBuilder,
        Expression<Func<TInterface, bool>> filterExpression)
    {
        var param = Expression.Parameter(entityTypeBuilder.Metadata.ClrType);
        var body = ReplacingExpressionVisitor.Replace(filterExpression.Parameters.Single(), param,
            filterExpression.Body);

        var lambdaExpression = Expression.Lambda(body, param);

        return entityTypeBuilder.HasQueryFilter(lambdaExpression);
    }
}

public class TenantIdValueGenerator : ValueGenerator<string>
{
    public override bool GeneratesTemporaryValues { get; }
        = false;

    public override string Next(EntityEntry entry)
    {
        if (entry is { Entity: ITenanted, Context: BurgerPanelDbContext appDbContext })
        {
            return appDbContext.TenantId;
        }

        throw new InvalidOperationException("Could not generate a new TenantId");
    }
}