using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace carservice_tracker_backend.Models;

[Table("cars")]
public class Car
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("brand")]
    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Column("model")]
    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    [Column("year")]
    public int? Year { get; set; }

    [Column("car_type")]
    [MaxLength(50)]
    public string CarType { get; set; } = string.Empty;

    [Column("fuel_type")]
    [MaxLength(50)]
    public string FuelType { get; set; } = string.Empty;

    [Column("color_hex")]
    [MaxLength(7)]
    public string ColorHex { get; set; } = string.Empty;

    [Column("color_name")]
    [MaxLength(100)]
    public string ColorName { get; set; } = string.Empty;

    [Column("license_plate")]
    [MaxLength(20)]
    public string? LicensePlate { get; set; }

    [Column("province")]
    [MaxLength(100)]
    public string? Province { get; set; }

    [Column("current_mileage")]
    public int CurrentMileage { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    public ICollection<ServiceLog> ServiceLogs { get; set; } = new List<ServiceLog>();
}
