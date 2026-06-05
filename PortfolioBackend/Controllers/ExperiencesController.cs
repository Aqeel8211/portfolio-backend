using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Data;
using PortfolioBackend.Models;

namespace PortfolioBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExperiencesController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public ExperiencesController(PortfolioDbContext context)
    {
        _context = context;
    }

    // GET: api/Experiences
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Experience>>> GetExperiences()
    {
        return await _context.Experiences.OrderBy(e => e.DisplayOrder).ToListAsync();
    }

    // GET: api/Experiences/current
    [HttpGet("current")]
    public async Task<ActionResult<IEnumerable<Experience>>> GetCurrentExperiences()
    {
        return await _context.Experiences.Where(e => e.IsCurrent).OrderBy(e => e.DisplayOrder).ToListAsync();
    }

    // GET: api/Experiences/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Experience>> GetExperience(int id)
    {
        var experience = await _context.Experiences.FindAsync(id);

        if (experience == null)
        {
            return NotFound();
        }

        return experience;
    }

    // POST: api/Experiences
    [HttpPost]
    public async Task<ActionResult<Experience>> PostExperience(Experience experience)
    {
        // Convert dates to UTC if they have values
        if (experience.StartDate.HasValue)
        {
            experience.StartDate = DateTime.SpecifyKind(experience.StartDate.Value, DateTimeKind.Utc);
        }
        if (experience.EndDate.HasValue)
        {
            experience.EndDate = DateTime.SpecifyKind(experience.EndDate.Value, DateTimeKind.Utc);
        }

        _context.Experiences.Add(experience);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetExperience), new { id = experience.Id }, experience);
    }

    // PUT: api/Experiences/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutExperience(int id, Experience experience)
    {
        if (id != experience.Id)
        {
            return BadRequest();
        }

        // Convert dates to UTC if they have values
        if (experience.StartDate.HasValue)
        {
            experience.StartDate = DateTime.SpecifyKind(experience.StartDate.Value, DateTimeKind.Utc);
        }
        if (experience.EndDate.HasValue)
        {
            experience.EndDate = DateTime.SpecifyKind(experience.EndDate.Value, DateTimeKind.Utc);
        }

        _context.Entry(experience).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ExperienceExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/Experiences/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExperience(int id)
    {
        var experience = await _context.Experiences.FindAsync(id);
        if (experience == null)
        {
            return NotFound();
        }

        _context.Experiences.Remove(experience);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ExperienceExists(int id)
    {
        return _context.Experiences.Any(e => e.Id == id);
    }
}