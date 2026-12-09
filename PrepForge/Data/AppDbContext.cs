using Microsoft.EntityFrameworkCore;
using PrepForge.Models;

namespace PrepForge.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Topic> Topics => Set<Topic>();
        public DbSet<Question> Questions => Set<Question>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Topic>().HasData(
            new Topic
            {
                Id = 1,
                Name = "C# Basics",
                Description = "Types, loops, methods" },
            new Topic
            {
                Id = 2,
                Name = "OOP",
                Description = "Classes, inheritance, polymorphism" },
            new Topic
            {
                Id = 3,
                Name = "SQL",
                Description = "Joins, grouping, indexes" });

        b.Entity<Question>().HasData(
            new Question
            {
                Id = 1,
                TopicId = 1,
                Difficulty = Difficulty.Easy,
                Text = "What is the difference between int and long?",
                Answer = "int is 32-bit, long is 64-bit, so long holds bigger numbers." },
            new Question
            {
                Id = 2,
                TopicId = 2,
                Difficulty = Difficulty.Medium,
                Text = "What is polymorphism?",
                Answer = "One interface, many behaviours. A base type reference can run a derived type's override." },
            new Question
            {
                Id = 3,
                TopicId = 3,
                Difficulty = Difficulty.Hard,
                Text = "INNER JOIN vs LEFT JOIN?",
                Answer = "INNER keeps only matching rows. LEFT keeps all left rows,with NULL where there is no match." });
            }
        }
    }