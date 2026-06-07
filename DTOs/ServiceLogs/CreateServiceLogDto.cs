using System.ComponentModel.DataAnnotations;

namespace carservice_tracker_backend.DTOs.ServiceLogs;

public class CreateServiceLogDto
{
    [Required]
    public Guid CarId { get; set; }

    [Required, MaxLength(50)]
    public string ServiceType { get; set; } = string.Empty;

    [Required]
    public DateOnly ServiceDate { get; set; }

    public int? MileageAtService { get; set; }
    public decimal? Cost { get; set; }

    [MaxLength(255)]
    public string? GarageName { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    [MaxLength(500)]
    public string? ReceiptUrl { get; set; }

    public DateOnly? NextDueDate { get; set; }
    public int? NextDueMileage { get; set; }
}
