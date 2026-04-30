using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripManagement.Data;
using TripManagement.Models;

namespace TripManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController: ControllerBase
{
    private readonly ApplicationDbContext _context;

    // Constructor to inject the database context
    public TeacherController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Read all teachers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Teacher>>> GetAllTeachers()
    {
        return await _context.Teachers.ToListAsync();
    }

    // Read a teacher by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Teacher>> GetTeacher(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher == null)
        {
            return NotFound();
        }
        return teacher;
    }

    // Read a teacher by identity number
    [HttpGet("byIdentity/{identityNumber}")]
    public async Task<ActionResult<Teacher>> GetTeacherByIndentityNumber(string identityNumber)
    {
        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.IdentityNumber == identityNumber);
        if (teacher == null)
        {
            return NotFound($"Teacher with Identity Number {identityNumber} not found");
        }
        return teacher;
    }

    // Read a teacher by ID
    [HttpGet("{id}/students")]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudentsByTeacher(int id)
    {
        var teacher = await _context.Teachers.
            Include(t => t.Grade).
            ThenInclude(g => g.Students).
            FirstOrDefaultAsync(t => t.Id == id);
        if (teacher == null || teacher.Grade == null)
        {
            return NotFound();
        }
        return Ok(teacher.Grade.Students);
    }

    // Create a new teacher
    [HttpPost] 
    public async Task<ActionResult<Teacher>> CreateTeacher(Teacher teacher)
    {
        var exists = await _context.Grades.AnyAsync(g=>g.Id == teacher.GradeId);

        if(!exists){
            return BadRequest($"Grade with ID {teacher.GradeId} does not exist");
        }

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTeacher), new { id = teacher.Id }, teacher);
    }

    //Returns the locations of his students
    [HttpGet("sync-by-identity/{identityNumber}")]
    public async Task<ActionResult> GetStudentsSyncByIdentity(string identityNumber)
    {
        var syncData = await _context.Students
            .Where(s => s.Grade.Teachers.Any(t => t.IdentityNumber == identityNumber))
            .Select(s => new {
                s.IdentityNumber, 
                Location = _context.StudentLastLocations
                    .Where(l => l.StudentIdentityNumber == s.IdentityNumber)
                    .Select(l => new { l.Latitude, l.Longitude, l.LastUpdate })
                    .FirstOrDefault()
            })
            .ToListAsync();

        return Ok(syncData);
    }
}