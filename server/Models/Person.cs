using System.ComponentModel.DataAnnotations;
namespace TripManagement.Models;

/// <summary>
/// Represents a Person in the trip management system.
/// </summary>
public abstract class Person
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
}