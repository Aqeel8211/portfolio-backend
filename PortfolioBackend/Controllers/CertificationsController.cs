using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Data;
using PortfolioBackend.Models;

namespace PortfolioBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CertificationsController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public CertificationsController(PortfolioDbContext context)
    {
        _context = context;
    }

    // GET: api/Certifications
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Certification>>> GetCertifications()
    {
        return await _context.Certifications
            .Where(c => c.IsVisible)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }

    // GET: api/Certifications/all (for admin - shows all including hidden)
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<Certification>>> GetAllCertifications()
    {
        return await _context.Certifications
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }

    // GET: api/Certifications/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Certification>> GetCertification(int id)
    {
        var certification = await _context.Certifications.FindAsync(id);

        if (certification == null)
        {
            return NotFound();
        }

        return certification;
    }

    // POST: api/Certifications
    [HttpPost]
    public async Task<ActionResult<Certification>> PostCertification(Certification certification)
    {
        certification.CreatedAt = DateTime.UtcNow;
        _context.Certifications.Add(certification);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCertification), new { id = certification.Id }, certification);
    }

    // PUT: api/Certifications/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCertification(int id, Certification certification)
    {
        if (id != certification.Id)
        {
            return BadRequest();
        }

        _context.Entry(certification).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CertificationExists(id))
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

    // DELETE: api/Certifications/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCertification(int id)
    {
        var certification = await _context.Certifications.FindAsync(id);
        if (certification == null)
        {
            return NotFound();
        }

        _context.Certifications.Remove(certification);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CertificationExists(int id)
    {
        return _context.Certifications.Any(e => e.Id == id);
    }
}