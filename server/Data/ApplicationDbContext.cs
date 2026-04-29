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

    protected override void OnModelCreating(ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);

        //A unique identification number for each teacher
        modelBuilder.Entity<Teacher>()
            .HasIndex(t=>t.IdentityNumber)
            .IsUnique();

        //A unique identification number for each student
        modelBuilder.Entity<Student>()
            .HasIndex(t=>t.IdentityNumber)
            .IsUnique();
    }
}