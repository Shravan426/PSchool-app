using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PschoolAPI.Data;
using PschoolAPI.Models;

namespace PschoolAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParentsController : ControllerBase
{
    private readonly PschoolDbContext _context;

    public ParentsController(PschoolDbContext context)
    {
        _context = context;
    }

    // GET: api/parents (List all)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Parent>>> GetParents()
    {
        return await _context.Parents.ToListAsync();
    }

    // GET: api/parents/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Parent>> GetParent(int id)
    {
        var parent = await _context.Parents.FindAsync(id);
        if (parent == null) return NotFound();
        return parent;
    }

    // POST: api/parents
    [HttpPost]
    public async Task<ActionResult<Parent>> PostParent(Parent parent)
    {
        _context.Parents.Add(parent);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetParent), new { id = parent.Id }, parent);
    }
    
    // PUT: api/parents/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutParent(int id, Parent parent)
    {
        if (id != parent.Id) return BadRequest();
        _context.Entry(parent).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }
    
    // DELETE: api/parents/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteParent(int id)
    {
        var parent = await _context.Parents.FindAsync(id);
        if (parent == null) return NotFound();
        _context.Parents.Remove(parent);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}