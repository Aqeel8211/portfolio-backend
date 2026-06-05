using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Data;
using PortfolioBackend.Models;

namespace PortfolioBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactController : ControllerBase
{
    private readonly PortfolioDbContext _context;

    public ContactController(PortfolioDbContext context)
    {
        _context = context;
    }

    // GET: api/Contact/messages
    [HttpGet("messages")]
    public async Task<ActionResult<IEnumerable<ContactMessage>>> GetMessages()
    {
        return await _context.ContactMessages.OrderByDescending(m => m.CreatedAt).ToListAsync();
    }

    // GET: api/Contact/messages/5
    [HttpGet("messages/{id}")]
    public async Task<ActionResult<ContactMessage>> GetMessage(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);

        if (message == null)
        {
            return NotFound();
        }

        return message;
    }

    // POST: api/Contact
    [HttpPost]
    public async Task<ActionResult<ContactMessage>> PostMessage(ContactMessage message)
    {
        message.CreatedAt = DateTime.UtcNow;
        message.IsRead = false;

        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();

        // Here you could also send an email notification
        // using SMTP or a service like SendGrid

        return Ok(new { success = true, message = "Message sent successfully!" });
    }

    // PUT: api/Contact/messages/5/read
    [HttpPut("messages/{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);
        if (message == null)
        {
            return NotFound();
        }

        message.IsRead = true;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Contact/messages/5
    [HttpDelete("messages/{id}")]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);
        if (message == null)
        {
            return NotFound();
        }

        _context.ContactMessages.Remove(message);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}