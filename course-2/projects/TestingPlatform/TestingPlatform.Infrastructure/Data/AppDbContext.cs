using Microsoft.EntityFrameworkCore;
using TestingPlatform.Domain.Models;
using TestingPlatform.Enums;
using TestingPlatform.Models;
namespace TestingPlatform.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<Direction> Directions => Set<Direction>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Test> Tests { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Attempt> Attempts => Set<Attempt>();
        public DbSet<TestResult> TestResults => Set<TestResult>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Email).IsUnique();
                e.HasIndex(x => x.Login).IsUnique();

                e.Property(x => x.Email).IsRequired();
                e.Property(x => x.Login).IsRequired();
                e.Property(x => x.PasswordHash).IsRequired();
                e.Property(x => x.FirstName).IsRequired();
                e.Property(x => x.LastName).IsRequired();

                e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasOne(x => x.Student)
                  .WithOne(s => s.User)
                  .HasForeignKey<Student>(s => s.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Student>(e =>
            {
                e.HasKey(x => x.Id);

                e.Property(x => x.Phone)
                  .HasMaxLength(30)
                  .IsRequired(); ;
                e.Property(x => x.VkProfileLink)
                  .IsRequired();
            });
            modelBuilder.Entity<Direction>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });
            modelBuilder.Entity<Course>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });
            modelBuilder.Entity<Project>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });
            modelBuilder.Entity<Group>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();

                e.HasOne(x => x.Direction)
                  .WithMany(d => d.Groups)
                  .HasForeignKey(x => x.DirectionId)
                  .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Course)
                 .WithMany(d => d.Groups)
                 .HasForeignKey(x => x.CourseId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Project)
                 .WithMany(d => d.Groups)
                 .HasForeignKey(x => x.ProjectId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasMany(x => x.Students)
                .WithMany(s => s.Groups);

                e.HasMany(x => x.Tests)
               .WithMany(t => t.Groups)
               .UsingEntity(j => j.ToTable("test_groups"));

                e.Property(x => x.DirectionId).IsRequired();
                e.Property(x => x.CourseId).IsRequired();
                e.Property(x => x.ProjectId).IsRequired();
            });


            modelBuilder.Entity<Test>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).IsRequired();
                e.Property(x => x.Description).IsRequired();
                e.Property(x => x.IsRepeatable).HasDefaultValue(false);
                e.Property(x => x.Type).HasConversion<string>();
                e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.PublishedAt).IsRequired();
                e.Property(x => x.Deadline).IsRequired();
                e.Property(x => x.IsPublic).HasDefaultValue(false);



                e.HasMany(x => x.Questions)
                  .WithOne(q => q.Test)
                  .OnDelete(DeleteBehavior.Cascade);

                e.HasMany(x => x.Students)
                .WithMany(s => s.Tests)
                .UsingEntity(j => j.ToTable("test_students"));

                e.HasMany(x => x.Projects)
               .WithMany(s => s.Tests)
               .UsingEntity(j => j.ToTable("test_projects"));

                e.HasMany(x => x.Courses)
               .WithMany(s => s.Tests)
               .UsingEntity(j => j.ToTable("test_courses"));

                e.HasMany(x => x.Directions)
               .WithMany(s => s.Tests)
               .UsingEntity(j => j.ToTable("test_directions"));
            });

            modelBuilder.Entity<Question>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Text).IsRequired();
                e.Property(x => x.Number).IsRequired();
                e.Property(x => x.Description).HasMaxLength(2000);
                e.Property(x => x.AnswerType).HasConversion<string>();
                e.Property(x => x.IsScoring).HasDefaultValue(true);
                e.Property(x => x.TestId).IsRequired();
                e.HasIndex(x => new { x.TestId, x.Number }).IsUnique();
            });

            modelBuilder.Entity<Answer>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Text).IsRequired();
                e.Property(x => x.IsCorrect).IsRequired();
                e.Property(x => x.QuestionId).IsRequired();

                e.HasOne(x => x.Question)
                .WithMany(q => q.Answers)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Attempt>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.StartedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasOne(x => x.Test)
                .WithMany(t => t.Attempts)
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Student)
                .WithMany(t => t.Attempts)
                .OnDelete(DeleteBehavior.Cascade);

                e.Property(x => x.TestId).IsRequired();
                e.Property(x => x.StudentId).IsRequired();
            });

            modelBuilder.Entity<UserAttemptAnswer>(e =>
            {
                e.HasKey(x => x.Id);

                e.HasOne(x => x.Attempt)
                .WithMany(a => a.UserAttemptAnswers)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Question)
               .WithMany(a => a.UserAttemptAnswers)
               .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.UserTextAnswer)
                .WithOne(a => a.UserAttemptAnswer);

                e.Property(x => x.AttemptId).IsRequired();
                e.Property(x => x.QuestionId).IsRequired();
                e.HasIndex(x => new { x.AttemptId, x.QuestionId }).IsUnique();
            });

            modelBuilder.Entity<UserSelectedOption>(e =>
            {
                e.HasKey(x => x.Id);

                e.HasOne(x => x.UserAttemptAnswer)
                .WithMany(a => a.UserSelectedOptions)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Answer)
               .WithMany(a => a.UserSelectedOptions)
               .OnDelete(DeleteBehavior.Restrict);

                e.Property(x => x.UserAttemptAnswerId).IsRequired();
                e.Property(x => x.AnswerId).IsRequired();
            });

            modelBuilder.Entity<UserTextAnswer>(e =>
            {
                e.HasKey(x => x.Id);

                e.Property(x => x.TextAnswer).IsRequired();
                e.Property(x => x.UserAttemptAnswerId).IsRequired();
            });

            modelBuilder.Entity<TestResult>(e =>
            {
                e.HasKey(x => x.Id);

                e.HasOne(x => x.Test)
               .WithMany(a => a.TestResults)
               .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Student)
               .WithMany(a => a.TestResults)
               .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Attempt)
               .WithMany(a => a.TestResults)
               .OnDelete(DeleteBehavior.Restrict);

                e.Property(x => x.Passed).IsRequired();
                e.Property(x => x.TestId).IsRequired();
                e.Property(x => x.AttemptId).IsRequired();
                e.Property(x => x.StudentId).IsRequired();

                e.HasIndex(x => new { x.TestId, x.AttemptId, x.StudentId }).IsUnique();
            });

            modelBuilder.Entity<RefreshToken>(e =>
            {
                e.HasKey(rt => rt.Id);
                e.HasIndex(rt => rt.TokenHash).IsUnique();
                e.Property(rt => rt.TokenHash).IsRequired();
                e.Property(rt => rt.UserId).IsRequired();

                e.HasOne(rt => rt.User)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(rt => rt.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<User>().HasData(
               new User
               {
                   Id = 100,
                   FirstName = "Иван",
                   MiddleName = "Иванович",
                   LastName = "Иванов",
                   Login = "manager",
                   Email = "manager@local",
                   PasswordHash = "$2a$11$pThhbbceEToQ9dK9L/7yo.hZ/hi6Kg4mlXa5Z0X8T3OF61O0wHGUW", // manager
                   Role = UserRole.Manager,
                   CreatedAt = DateTime.UtcNow
               }
               );
        }
    }
}
