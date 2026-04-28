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
        if(!string.IsNullOrWhiteSpace(teacher.GradeName))
        {
            var existingGrade = await _context.Grades.
            FirstOrDefaultAsync(g => g.Name == teacher.GradeName);
            if(existingGrade == null)
            {
                existingGrade = new Grade { Name = teacher.GradeName };
                _context.Grades.Add(existingGrade);
                await _context.SaveChangesAsync();
            }

            teacher.GradeId = existingGrade.Id;
        }

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTeacher), new { id = teacher.Id }, teacher);
    }
}