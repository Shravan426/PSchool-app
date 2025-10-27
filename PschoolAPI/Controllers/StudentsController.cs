using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PschoolAPI.Data;
using PschoolAPI.Models;

namespace PschoolAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly PschoolDbContext _context;

    public StudentsController(PschoolDbContext context)
    {
        _context = context;
    }

    // GET: api/students (all) or api/students?parentId=5 (filtered)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents(int? parentId = null)
    {
        IQueryable<Student> students = _context.Students.Include(s => s.Parent);
        if (parentId.HasValue)
        {
        students = students.Where(s => s.ParentId == parentId.Value);
        }
    return await students.ToListAsync();  
    }

    // GET: api/students/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _context.Students.Include(s => s.Parent).FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();
        return student;
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<Student>> PostStudent(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    // PUT: api/students/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutStudent(int id, Student student)
    {
        if (id != student.Id) return BadRequest();
        _context.Entry(student).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/students/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}