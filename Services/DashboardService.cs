using carservice_tracker_backend.Data;
using carservice_tracker_backend.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace carservice_tracker_backend.Services;

public class DashboardService
{
    // Dependencies
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    // Queries

    public async Task<DashboardSummaryDto> GetSummaryAsync(Guid userId)
    {
        var carIds = await _db.Cars
            .Where(c => c.UserId == userId && c.IsActive)
            .Select(c => c.Id)
            .ToListAsync();

        var totalServiceLogs = await _db.ServiceLogs
            .CountAsync(s => carIds.Contains(s.CarId));

        var totalCost = await _db.ServiceLogs
            .Where(s => carIds.Contains(s.CarId))
            .SumAsync(s => s.Cost ?? 0);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var upcoming = await _db.ServiceLogs
            .Include(s => s.Car)
            .Where(s => carIds.Contains(s.CarId) && s.NextDueDate.HasValue && s.NextDueDate >= today)
            .OrderBy(s => s.NextDueDate)
            .Take(5)
            .Select(s => new UpcomingServiceDto
            {
                ServiceLogId = s.Id,
                CarBrand = s.Car.Brand,
                CarModel = s.Car.Model,
                ServiceType = s.ServiceType,
                NextDueDate = s.NextDueDate!.Value,
                DaysRemaining = s.NextDueDate!.Value.DayNumber - today.DayNumber
            })
            .ToListAsync();

        return new DashboardSummaryDto
        {
            TotalCars = carIds.Count,
            TotalServiceLogs = totalServiceLogs,
            TotalCost = totalCost,
            UpcomingServices = upcoming
        };
    }
}
