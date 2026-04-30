using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripManagement.Data;
using TripManagement.Models; 
using TripManagement.DTOs; 
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class LocationController : ControllerBase {
    private readonly ApplicationDbContext _context;

    public LocationController(ApplicationDbContext context) => _context = context;

    //Updating the student's location on the server
    [HttpPost("update")]
    public async Task<IActionResult> UpdateLocation([FromBody] LocationUpdateDto dto) {
        //Coordinate conversion
        double ConvertDMS(DMSValue dms) => 
            double.Parse(dms.Degrees) + (double.Parse(dms.Minutes) / 60.0) + (double.Parse(dms.Seconds) / 3600.0);

        double lat = ConvertDMS(dto.Coordinates.Latitude);
        double lng = ConvertDMS(dto.Coordinates.Longitude);

        //Checking if a student location already exists
        var existingLocation = await _context.StudentLastLocations
            .FirstOrDefaultAsync(l => l.StudentIdentityNumber == dto.ID);

        if (existingLocation != null) {
            existingLocation.Latitude = lat;
            existingLocation.Longitude = lng;
            existingLocation.LastUpdate = DateTime.Parse(dto.Time);
        } else {
            _context.StudentLastLocations.Add(new StudentLastLocation {
                StudentIdentityNumber = dto.ID,
                Latitude = lat,
                Longitude = lng,
                LastUpdate = DateTime.Parse(dto.Time)
            });
        }

        await _context.SaveChangesAsync();
        return Ok();
    }
}