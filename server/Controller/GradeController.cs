using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripManagement.Data;
using TripManagement.Models;

namespace TripManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class GradeController: ControllerBase
{
    private readonly ApplicationDbContext _context;

    // Constructor to inject the database context
    public GradeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Read all grades
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Grade>>> GetAllGrades()
    {
        return await _context.Grades.ToListAsync();
    }

    // Read a grade by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Grade>> GetGradeById(int id)
    {
        var grade = await _context.Grades.
            Include(g => g.Students).
            FirstOrDefaultAsync(g => g.Id == id);
        if (grade == null)
        {
            return NotFound();
        }
        return grade;
    }
}