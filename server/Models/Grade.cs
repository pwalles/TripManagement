using System.ComponentModel.DataAnnotations;
namespace TripManagement.Models;

/// <summary>
/// Represents a class in the trip management system.
/// </summary>
public class Grade
{
    public int Id {get; private set;}
    [Required]
    public string Name {get; set;} = string.Empty;

    public List<Student> Students {get; set;} = new();
}