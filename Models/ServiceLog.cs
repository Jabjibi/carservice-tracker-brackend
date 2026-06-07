using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace carservice_tracker_backend.Models;

[Table("service_logs")]
public class ServiceLog
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("car_id")]
    public Guid CarId { get; set; }

    [Column("service_type")]
    [MaxLength(50)]
    public string ServiceType { get; set; } = string.Empty;

    [Column("service_date")]
    public DateOnly ServiceDate { get; set; }

    [Column("mileage_at_service")]
    public int? MileageAtService { get; set; }

    [Column("cost")]
    public decimal? Cost { get; set; }

    [Column("garage_name")]
    [MaxLength(255)]
    public string? GarageName { get; set; }

    [Column("notes")]
    [MaxLength(2000)]
    public string? Notes { get; set; }

    [Column("receipt_url")]
    [MaxLength(500)]
    public string? ReceiptUrl { get; set; }

    [Column("next_due_date")]
    public DateOnly? NextDueDate { get; set; }

    [Column("next_due_mileage")]
    public int? NextDueMileage { get; set; }

    [Column("notified")]
    public bool Notified { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("CarId")]
    public Car Car { get; set; } = null!;
}
