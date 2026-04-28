using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripManagement.Data;
using TripManagement.Models;

namespace TripManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController: ControllerBase
{
    private readonly ApplicationDbContext _context;

    // Constructor to inject the database context
    public StudentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Read all students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
    {
        return await _context.Students.ToListAsync();
    }

    // Read a student by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudentById(int id)
    {
    
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }
        return student;
    }

    // Create a new student
    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent(Student student)
    {
        var exists = await _context.Grades.AnyAsync(g => g.Id == student.GradeId);
        if (!exists)
        {
            return BadRequest($"Grade with ID {student.GradeId} does not exist.");
        }

        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
    }
}