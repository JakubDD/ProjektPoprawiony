using Microsoft.EntityFrameworkCore;
using QuizDomain.Entities;

namespace QuizData.Db
{
    public class QuizDbContext : DbContext
    {
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Answer> Answers => Set<Answer>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=QuizDb;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // QUIZ -> QUESTIONS
            modelBuilder.Entity<Quiz>()
                .HasMany(q => q.QuestionEntities)   // ✅ property, nie metoda
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            // QUESTION -> ANSWERS
            modelBuilder.Entity<Question>()
                .HasMany(q => q.AnswerEntities)     // ✅ property, nie metoda
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}