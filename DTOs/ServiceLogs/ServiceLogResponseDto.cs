namespace carservice_tracker_backend.DTOs.ServiceLogs;

public class ServiceLogResponseDto
{
    public Guid Id { get; set; }
    public Guid CarId { get; set; }
    public string ServiceType { get; set; } = string.Empty;
    public DateOnly ServiceDate { get; set; }
    public int? MileageAtService { get; set; }
    public decimal? Cost { get; set; }
    public string? GarageName { get; set; }
    public string? Notes { get; set; }
    public string? ReceiptUrl { get; set; }
    public DateOnly? NextDueDate { get; set; }
    public int? NextDueMileage { get; set; }
    public bool Notified { get; set; }
    public DateTime CreatedAt { get; set; }
}
