using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripManagement.Models;
/// <summary>
/// Student location
/// </summary>
public class StudentLastLocation {
    [Key]
    public int Id { get; set; }

    [Required]
    public string StudentIdentityNumber { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime LastUpdate { get; set; }

    public int? StudentId { get; set; } 
    [ForeignKey("StudentId")]
    public Student? Student { get; set; }
}