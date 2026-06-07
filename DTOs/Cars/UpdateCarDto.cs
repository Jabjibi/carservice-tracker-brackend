using System.ComponentModel.DataAnnotations;

namespace carservice_tracker_backend.DTOs.Cars;

public class UpdateCarDto
{
    [MaxLength(100)]
    public string? Brand { get; set; }

    [MaxLength(100)]
    public string? Model { get; set; }

    public int? Year { get; set; }

    [MaxLength(50)]
    public string? CarType { get; set; }

    [MaxLength(50)]
    public string? FuelType { get; set; }

    [MaxLength(7)]
    public string? ColorHex { get; set; }

    [MaxLength(100)]
    public string? ColorName { get; set; }

    [MaxLength(20)]
    public string? LicensePlate { get; set; }

    [MaxLength(100)]
    public string? Province { get; set; }

    public int? CurrentMileage { get; set; }
}
