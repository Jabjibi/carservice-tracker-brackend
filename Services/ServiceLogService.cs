using carservice_tracker_backend.Data;
using carservice_tracker_backend.DTOs.ServiceLogs;
using carservice_tracker_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace carservice_tracker_backend.Services;

public class ServiceLogService
{
    // Dependencies
    private readonly AppDbContext _db;

    public ServiceLogService(AppDbContext db)
    {
        _db = db;
    }

    // Queries

    public async Task<List<ServiceLogResponseDto>> GetByCarAsync(Guid carId, Guid userId)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == carId && c.UserId == userId && c.IsActive);
        if (!carExists) return new List<ServiceLogResponseDto>();

        return await _db.ServiceLogs
            .Where(s => s.CarId == carId)
            .OrderByDescending(s => s.ServiceDate)
            .Select(s => ToDto(s))
            .ToListAsync();
    }

    public async Task<ServiceLogResponseDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var log = await _db.ServiceLogs
            .Include(s => s.Car)
            .FirstOrDefaultAsync(s => s.Id == id && s.Car.UserId == userId);
        return log is null ? null : ToDto(log);
    }

    // Commands

    public async Task<ServiceLogResponseDto?> CreateAsync(Guid userId, CreateServiceLogDto dto)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == dto.CarId && c.UserId == userId && c.IsActive);
        if (!carExists) return null;

        var log = new ServiceLog
        {
            CarId = dto.CarId,
            ServiceType = dto.ServiceType,
            ServiceDate = dto.ServiceDate,
            MileageAtService = dto.MileageAtService,
            Cost = dto.Cost,
            GarageName = dto.GarageName,
            Notes = dto.Notes,
            ReceiptUrl = dto.ReceiptUrl,
            NextDueDate = dto.NextDueDate,
            NextDueMileage = dto.NextDueMileage,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.ServiceLogs.Add(log);
        await _db.SaveChangesAsync();
        return ToDto(log);
    }

    public async Task<ServiceLogResponseDto?> UpdateAsync(Guid id, Guid userId, CreateServiceLogDto dto)
    {
        var log = await _db.ServiceLogs
            .Include(s => s.Car)
            .FirstOrDefaultAsync(s => s.Id == id && s.Car.UserId == userId);
        if (log is null) return null;

        log.ServiceType = dto.ServiceType;
        log.ServiceDate = dto.ServiceDate;
        log.MileageAtService = dto.MileageAtService;
        log.Cost = dto.Cost;
        log.GarageName = dto.GarageName;
        log.Notes = dto.Notes;
        log.ReceiptUrl = dto.ReceiptUrl;
        log.NextDueDate = dto.NextDueDate;
        log.NextDueMileage = dto.NextDueMileage;
        log.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(log);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var log = await _db.ServiceLogs
            .Include(s => s.Car)
            .FirstOrDefaultAsync(s => s.Id == id && s.Car.UserId == userId);
        if (log is null) return false;

        _db.ServiceLogs.Remove(log);
        await _db.SaveChangesAsync();
        return true;
    }

    // Mapping

    private static ServiceLogResponseDto ToDto(ServiceLog log) => new()
    {
        Id = log.Id,
        CarId = log.CarId,
        ServiceType = log.ServiceType,
        ServiceDate = log.ServiceDate,
        MileageAtService = log.MileageAtService,
        Cost = log.Cost,
        GarageName = log.GarageName,
        Notes = log.Notes,
        ReceiptUrl = log.ReceiptUrl,
        NextDueDate = log.NextDueDate,
        NextDueMileage = log.NextDueMileage,
        Notified = log.Notified,
        CreatedAt = log.CreatedAt
    };
}
