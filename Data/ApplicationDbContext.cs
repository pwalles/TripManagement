using Microsoft.EntityFrameworkCore;
using TripManagement.Models;
using TripManagement.Data;

namespace TripManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): 
        base(options){ }
    
    public DbSet<Teacher> Teachers {get; set;}
    public DbSet<Student> Students {get; set;}
    public DbSet<Grade> Grades {get; set;}
}