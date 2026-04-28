using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace TripManagement.Models;

/// <summary>
/// Represents a teacher in the trip management system.
/// </summary>
public class Teacher
{
    public int Id {get; private set;}
    [Required]
    [StringLength(9)]
    public string IdentityNumber {get; set;} = string.Empty;
    [Required]
    public string FirstName {get; set;} = string.Empty; 
    [Required]
    public string LastName {get; set;} = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    [Required]
    public string GradeName {get; set;} = string.Empty;

// Foreign key to the related grade
    public int GradeId {get; set;}
    
    [JsonIgnore]
    public Grade? Grade { get; set; }
}