using System.ComponentModel.DataAnnotations;
namespace TripManagement.Models;

/// <summary>
/// Represents a student in the trip management system, The student inherits from a person
/// </summary>
public class Student :Person
{
    // Foreign key to the related grade
    public int GradeId {get; set;}
}