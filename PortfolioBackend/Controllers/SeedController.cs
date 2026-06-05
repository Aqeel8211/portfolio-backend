using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Data;
using PortfolioBackend.Models;

namespace PortfolioBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SeedController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public SeedController(PortfolioDbContext context)
    {
        _context = context;
    }

    [HttpPost("populate")]
    public async Task<IActionResult> PopulateDatabase()
    {
        // Clear existing data
        _context.Projects.RemoveRange(_context.Projects);
        _context.Experiences.RemoveRange(_context.Experiences);
        await _context.SaveChangesAsync();

        // Add your real projects
        var projects = new List<Project>
        {
            new Project
            {
                Title = "E-Commerce Platform",
                Description = "Full-stack e-commerce solution with real-time inventory and payment integration",
                LongDescription = "Built a complete e-commerce platform with React frontend and .NET 8 backend. Features include user authentication, product management, shopping cart, order processing, and payment gateway integration.",
                Problem = "Small businesses need an affordable, scalable e-commerce solution with modern features",
                Solution = "Implemented Redis caching for product queries and WebSocket for real-time inventory",
                Role = "Lead Full Stack Developer",
                Technologies = "React,.NET 8,PostgreSQL,Stripe API,Tailwind,Entity Framework",
                Features = "JWT authentication with role-based access;Real-time inventory management;Shopping cart with local storage;Order tracking and history;Admin dashboard for product management;Stripe payment integration",
                Challenges = "Optimizing database queries for product search and implementing real-time inventory updates",
                DemoUrl = "https://demo-ecommerce.com",
                GithubUrl = "https://github.com/yourusername/ecommerce",
                Category = "fullstack",
                Date = "2024",
                IsFeatured = true
            },
            // Add more projects...
        };

        _context.Projects.AddRange(projects);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Database populated successfully!" });
    }
}