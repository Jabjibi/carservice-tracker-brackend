using carservice_tracker_backend.Data;
using carservice_tracker_backend.DTOs.Cars;
using carservice_tracker_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace carservice_tracker_backend.Services;

public class CarService
{
    // Dependencies
    private readonly AppDbContext _db;

    public CarService(AppDbContext db)
    {
        _db = db;
    }

    // Queries

    public async Task<List<CarResponseDto>> GetAllAsync(Guid userId)
    {
        return await _db.Cars
            .Where(c => c.UserId == userId && c.IsActive)
            .Select(c => ToDto(c))
            .ToListAsync();
    }

    public async Task<CarResponseDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && c.IsActive);
        return car is null ? null : ToDto(car);
    }

    // Commands

    public async Task<CarResponseDto> CreateAsync(Guid userId, CreateCarDto dto)
    {
        var car = new Car
        {
            UserId = userId,
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            CarType = dto.CarType,
            FuelType = dto.FuelType,
            ColorHex = dto.ColorHex,
            ColorName = dto.ColorName,
            LicensePlate = dto.LicensePlate,
            Province = dto.Province,
            CurrentMileage = dto.CurrentMileage,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Cars.Add(car);
        await _db.SaveChangesAsync();
        return ToDto(car);
    }

    public async Task<CarResponseDto?> UpdateAsync(Guid id, Guid userId, UpdateCarDto dto)
    {
        var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && c.IsActive);
        if (car is null) return null;

        if (dto.Brand is not null) car.Brand = dto.Brand;
        if (dto.Model is not null) car.Model = dto.Model;
        if (dto.Year.HasValue) car.Year = dto.Year;
        if (dto.CarType is not null) car.CarType = dto.CarType;
        if (dto.FuelType is not null) car.FuelType = dto.FuelType;
        if (dto.ColorHex is not null) car.ColorHex = dto.ColorHex;
        if (dto.ColorName is not null) car.ColorName = dto.ColorName;
        if (dto.LicensePlate is not null) car.LicensePlate = dto.LicensePlate;
        if (dto.Province is not null) car.Province = dto.Province;
        if (dto.CurrentMileage.HasValue) car.CurrentMileage = dto.CurrentMileage.Value;
        car.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(car);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var car = await _db.Cars.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && c.IsActive);
        if (car is null) return false;

        car.IsActive = false;
        car.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    // Mapping

    private static CarResponseDto ToDto(Car car) => new()
    {
        Id = car.Id,
        Brand = car.Brand,
        Model = car.Model,
        Year = car.Year,
        CarType = car.CarType,
        FuelType = car.FuelType,
        ColorHex = car.ColorHex,
        ColorName = car.ColorName,
        LicensePlate = car.LicensePlate,
        Province = car.Province,
        CurrentMileage = car.CurrentMileage,
        IsActive = car.IsActive,
        CreatedAt = car.CreatedAt
    };
}
