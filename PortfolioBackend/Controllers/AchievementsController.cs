using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Data;
using PortfolioBackend.Models;

namespace PortfolioBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AchievementsController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public AchievementsController(PortfolioDbContext context)
    {
        _context = context;
    }

    // GET: api/Achievements
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Achievement>>> GetAchievements()
    {
        return await _context.Achievements.OrderBy(a => a.DisplayOrder).ToListAsync();
    }

    // GET: api/Achievements/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Achievement>> GetAchievement(int id)
    {
        var achievement = await _context.Achievements.FindAsync(id);

        if (achievement == null)
        {
            return NotFound();
        }

        return achievement;
    }

    // POST: api/Achievements
    [HttpPost]
    public async Task<ActionResult<Achievement>> PostAchievement(Achievement achievement)
    {
        // Convert date to UTC if it has a value
        if (achievement.Date.HasValue)
        {
            achievement.Date = DateTime.SpecifyKind(achievement.Date.Value, DateTimeKind.Utc);
        }

        _context.Achievements.Add(achievement);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAchievement), new { id = achievement.Id }, achievement);
    }

    // PUT: api/Achievements/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAchievement(int id, Achievement achievement)
    {
        if (id != achievement.Id)
        {
            return BadRequest("ID mismatch");
        }

        // Log what we're receiving
        Console.WriteLine($"Updating Achievement ID: {id}");
        Console.WriteLine($"Title: {achievement.Title}");
        Console.WriteLine($"ImageUrl: {achievement.ImageUrl}");
        Console.WriteLine($"Date: {achievement.Date}");

        // Convert date to UTC if it has a value
        if (achievement.Date.HasValue)
        {
            achievement.Date = DateTime.SpecifyKind(achievement.Date.Value, DateTimeKind.Utc);
        }

        _context.Entry(achievement).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            Console.WriteLine("Update successful!");
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Console.WriteLine($"Concurrency error: {ex.Message}");
            if (!AchievementExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner error: {ex.InnerException.Message}");
            }
            return BadRequest(ex.Message);
        }

        return NoContent();
    }

    // DELETE: api/Achievements/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAchievement(int id)
    {
        var achievement = await _context.Achievements.FindAsync(id);
        if (achievement == null)
        {
            return NotFound();
        }

        _context.Achievements.Remove(achievement);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AchievementExists(int id)
    {
        return _context.Achievements.Any(e => e.Id == id);
    }
}