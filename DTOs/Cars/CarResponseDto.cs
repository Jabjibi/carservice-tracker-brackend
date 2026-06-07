namespace carservice_tracker_backend.DTOs.Cars;

public class CarResponseDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string CarType { get; set; } = string.Empty;
    public string FuelType { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public string? LicensePlate { get; set; }
    public string? Province { get; set; }
    public int CurrentMileage { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
