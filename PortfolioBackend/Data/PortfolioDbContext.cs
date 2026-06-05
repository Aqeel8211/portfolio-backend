using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Models;

namespace PortfolioBackend.Data;

public class PortfolioDbContext : DbContext
{
    public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<Experience> Experiences { get; set; }
    public DbSet<Education> Educations { get; set; }
    public DbSet<Achievement> Achievements { get; set; }

    public DbSet<Certification> Certifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table names
        modelBuilder.Entity<Project>().ToTable("Projects");
        modelBuilder.Entity<ContactMessage>().ToTable("ContactMessages");
        modelBuilder.Entity<Skill>().ToTable("Skills");
        modelBuilder.Entity<Experience>().ToTable("Experiences");
        modelBuilder.Entity<Education>().ToTable("Educations");
        modelBuilder.Entity<Achievement>().ToTable("Achievements");

        // Seed some initial data
        modelBuilder.Entity<Skill>().HasData(
            new Skill { Id = 1, Name = "React", Category = "Frontend", Proficiency = 90, DisplayOrder = 1 },
            new Skill { Id = 2, Name = "JavaScript/TypeScript", Category = "Frontend", Proficiency = 85, DisplayOrder = 2 },
            new Skill { Id = 3, Name = "HTML5/CSS3", Category = "Frontend", Proficiency = 90, DisplayOrder = 3 },
            new Skill { Id = 4, Name = "Tailwind CSS", Category = "Frontend", Proficiency = 85, DisplayOrder = 4 },
            new Skill { Id = 5, Name = "C# .NET 8", Category = "Backend", Proficiency = 85, DisplayOrder = 5 },
            new Skill { Id = 6, Name = "Web API", Category = "Backend", Proficiency = 85, DisplayOrder = 6 },
            new Skill { Id = 7, Name = "Entity Framework", Category = "Backend", Proficiency = 80, DisplayOrder = 7 },
            new Skill { Id = 8, Name = "PostgreSQL", Category = "Database", Proficiency = 80, DisplayOrder = 8 },
            new Skill { Id = 9, Name = "Git/GitHub", Category = "Tools", Proficiency = 85, DisplayOrder = 9 }
        );

        modelBuilder.Entity<Achievement>().HasData(
            new Achievement
            {
                Id = 1,
                Title = "PM Laptop Scheme Recipient",
                Description = "Awarded laptop on pure merit for being the topper of the class/session",
                IconName = "FaMedal",
                Year = "2024",
                DisplayOrder = 1
            }
        );

        modelBuilder.Entity<Education>().HasData(
            new Education
            {
                Id = 1,
                Degree = "BS Computer Science (7th Semester)",
                Institution = "University of Poonch Rawalakot",
                Duration = "2021 - Present",
                Description = "Currently pursuing Bachelor degree in Computer Science",
                Achievements = "Currently in 7th semester - Ongoing; CGPA: 3.5/4.0; PM Laptop Scheme Recipient - Class Topper; Relevant Coursework: Data Structures, Algorithms, Database Systems, Web Development",
                DisplayOrder = 1
            },
            new Education
            {
                Id = 2,
                Degree = "ICS (Computer Science, Physics, Mathematics)",
                Institution = "Haveli Model Science College",
                Duration = "2019 - 2021",
                Description = "Intermediate in Computer Science",
                Achievements = "Major: Computer Science, Physics, Mathematics; Completed with excellent grades; Active participant in programming competitions",
                DisplayOrder = 2
            },
            new Education
            {
                Id = 3,
                Degree = "Matriculation (Computer Science)",
                Institution = "Govt Higher Secondary School Mumtazabad",
                Duration = "2017 - 2019",
                Description = "Secondary School Education with Computer Science",
                Achievements = "Major: Computer Science, Physics, Mathematics, Chemistry; Strong foundation in sciences and computer studies; Secured excellent marks in board examinations",
                DisplayOrder = 3
            }
        );
    }
}