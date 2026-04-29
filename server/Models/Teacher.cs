using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace TripManagement.Models;

/// <summary>
/// Represents a teacher in the trip management system, The teacher inherits from a person
/// </summary>
public class Teacher: Person
{
// Foreign key to the related grade
    public int GradeId {get; set;}
    
    [JsonIgnore]
    public Grade? Grade { get; set; }
}