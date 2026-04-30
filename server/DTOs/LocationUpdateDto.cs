namespace TripManagement.DTOs;
/// <summary>
/// Data Transfer Object (DTO) for student location updates, including geographical coordinates in Degrees, Minutes, and Seconds (DMS) format.
/// </summary>

public class LocationUpdateDto{
    public string ID{ get; set;}
    public CoordinatesDto Coordinates { get; set; }
    public string Time { get; set; }
}

public class CoordinatesDto {
    public DMSValue Longitude { get; set; }
    public DMSValue Latitude { get; set; }
}

public class DMSValue {
    public string Degrees { get; set; }
    public string Minutes { get; set; }
    public string Seconds { get; set; }
}