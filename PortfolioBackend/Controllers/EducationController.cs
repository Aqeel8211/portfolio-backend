using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Data;
using PortfolioBackend.Models;

namespace PortfolioBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EducationController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public EducationController(PortfolioDbContext context)
    {
        _context = context;
    }

    // GET: api/Education
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Education>>> GetEducations()
    {
        return await _context.Educations.OrderBy(e => e.DisplayOrder).ToListAsync();
    }

    // GET: api/Education/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Education>> GetEducation(int id)
    {
        var education = await _context.Educations.FindAsync(id);

        if (education == null)
        {
            return NotFound();
        }

        return education;
    }

    // POST: api/Education
    [HttpPost]
    public async Task<ActionResult<Education>> PostEducation(Education education)
    {
        _context.Educations.Add(education);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEducation), new { id = education.Id }, education);
    }

    // PUT: api/Education/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEducation(int id, Education education)
    {
        // Add this logging
        Console.WriteLine($"=== PUT EDUCATION ===");
        Console.WriteLine($"URL ID: {id}");
        Console.WriteLine($"Body ID: {education.Id}");
        Console.WriteLine($"StartDate: {education.StartDate}");
        Console.WriteLine($"EndDate: {education.EndDate}");

        if (id != education.Id)
        {
            Console.WriteLine($"ERROR: ID mismatch!");
            return BadRequest("ID mismatch");
        }

        _context.Entry(education).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            Console.WriteLine($"SUCCESS: Education updated!");
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Console.WriteLine($"Concurrency error: {ex.Message}");
            if (!EducationExists(id))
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
            Console.WriteLine($"ERROR: {ex.Message}");
            Console.WriteLine($"Inner: {ex.InnerException?.Message}");
            return BadRequest(ex.Message);
        }

        return NoContent();
    }

    // DELETE: api/Education/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEducation(int id)
    {
        var education = await _context.Educations.FindAsync(id);
        if (education == null)
        {
            return NotFound();
        }

        _context.Educations.Remove(education);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EducationExists(int id)
    {
        return _context.Educations.Any(e => e.Id == id);
    }
}