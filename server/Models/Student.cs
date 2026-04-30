using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace TripManagement.Models;

/// <summary>
/// Represents a student in the trip management system, The student inherits from a person
/// </summary>
public class Student :Person
{
    // Foreign key to the related grade
    public int GradeId {get; set;}

    [ForeignKey("GradeId")]
    [JsonIgnore]
    public Grade? Grade { get; set; }
}