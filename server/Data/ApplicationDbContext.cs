using Microsoft.EntityFrameworkCore;
using TripManagement.Models;
using TripManagement.Data;

namespace TripManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): 
        base(options){ }
    
    public DbSet<Person> Persons {get; set;}
    public DbSet<Teacher> Teachers {get; set;}
    public DbSet<Student> Students {get; set;}
    public DbSet<Grade> Grades {get; set;}
    public DbSet<StudentLastLocation> StudentLastLocations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);

        //A unique identification number for each Person
        modelBuilder.Entity<Person>()
            .HasIndex(t=>t.IdentityNumber)
            .IsUnique();

        //Create 7 classes in advance
        modelBuilder.Entity<Grade>().HasData(
            new Grade {Id = 1, Name ="ו1"},
            new Grade {Id = 2, Name ="ו2"},
            new Grade {Id = 3, Name ="ו3"},
            new Grade {Id = 4, Name ="ו4"},
            new Grade {Id = 5, Name ="ו5"},
            new Grade {Id = 6, Name ="ו6"},
            new Grade {Id = 7, Name ="ו7"}
        );
    }
}