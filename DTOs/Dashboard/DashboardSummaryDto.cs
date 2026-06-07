namespace carservice_tracker_backend.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalCars { get; set; }
    public int TotalServiceLogs { get; set; }
    public decimal TotalCost { get; set; }
    public List<UpcomingServiceDto> UpcomingServices { get; set; } = new();
}

public class UpcomingServiceDto
{
    public Guid ServiceLogId { get; set; }
    public string CarBrand { get; set; } = string.Empty;
    public string CarModel { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public DateOnly NextDueDate { get; set; }
    public int DaysRemaining { get; set; }
}
