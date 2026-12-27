using BE_DotNet8.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE_DotNet8.Data
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<KnowledgeArticle> KnowledgeArticles => Set<KnowledgeArticle>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<AiSuggestion> AiSuggestions => Set<AiSuggestion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUsers(modelBuilder);
            ConfigureKnowledgeArticles(modelBuilder);
            ConfigureQuestions(modelBuilder);
            ConfigureAiSuggestions(modelBuilder);
        }

        private static void ConfigureUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
                entity.HasIndex(x => x.Email).IsUnique();

                entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Role).HasMaxLength(20).IsRequired();
                entity.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }

        private static void ConfigureKnowledgeArticles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KnowledgeArticle>(entity =>
            {
                entity.ToTable("KnowledgeArticles");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Content).IsRequired();
                entity.Property(x => x.Tags).HasMaxLength(300);

                entity.Property(x => x.EmbeddingJson)
                    .HasColumnType("nvarchar(max)");

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(x => x.UpdatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }

        private static void ConfigureQuestions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Question>(entity =>
            {
                entity.ToTable("Questions");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title).HasMaxLength(250).IsRequired();
                entity.Property(x => x.Body).IsRequired();
                entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
                entity.Property(x => x.AdminNote).HasMaxLength(500);

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(x => x.AskedBy)
                    .WithMany(x => x.AskedQuestions)
                    .HasForeignKey(x => x.AskedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.ReviewedBy)
                    .WithMany(x => x.ReviewedQuestions)
                    .HasForeignKey(x => x.ReviewedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void ConfigureAiSuggestions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AiSuggestion>(entity =>
            {
                entity.ToTable("AiSuggestions");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.SuggestedAnswer).IsRequired();

                entity.Property(x => x.Confidence)
                    .HasPrecision(3, 2)
                    .IsRequired();

                entity.Property(x => x.SourceArticleIdsJson)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Reasoning).HasMaxLength(500);
                entity.Property(x => x.ModelUsed).HasMaxLength(80).IsRequired();

                entity.Property(x => x.Decision)
                    .HasMaxLength(20)
                    .HasDefaultValue("Pending");

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(x => x.Question)
                    .WithMany(x => x.AiSuggestions)
                    .HasForeignKey(x => x.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
