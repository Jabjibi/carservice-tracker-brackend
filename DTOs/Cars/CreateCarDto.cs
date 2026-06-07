using System.ComponentModel.DataAnnotations;

namespace carservice_tracker_backend.DTOs.Cars;

public class CreateCarDto
{
    [Required, MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    public int? Year { get; set; }

    [Required, MaxLength(50)]
    public string CarType { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string FuelType { get; set; } = string.Empty;

    [Required, MaxLength(7)]
    public string ColorHex { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ColorName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? LicensePlate { get; set; }

    [MaxLength(100)]
    public string? Province { get; set; }

    public int CurrentMileage { get; set; }
}
