using carservice_tracker_backend.DTOs.Cars;
using carservice_tracker_backend.DTOs.ServiceLogs;
using carservice_tracker_backend.Helpers;
using carservice_tracker_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace carservice_tracker_backend.Controllers;

[Authorize]
[ApiController]
[Route("api/cars")]
public class CarsController : ControllerBase
{
    // Dependencies
    private readonly CarService _carService;
    private readonly ServiceLogService _serviceLogService;

    public CarsController(CarService carService, ServiceLogService serviceLogService)
    {
        _carService = carService;
        _serviceLogService = serviceLogService;
    }

    // Endpoints

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CarResponseDto>>>> GetAll()
    {
        var cars = await _carService.GetAllAsync(GetUserId());
        return Ok(ApiResponse<List<CarResponseDto>>.Ok(cars));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CarResponseDto>>> GetById(Guid id)
    {
        var car = await _carService.GetByIdAsync(id, GetUserId());
        if (car is null) return NotFound(ApiResponse<CarResponseDto>.Fail("ไม่พบรถที่ระบุ"));
        return Ok(ApiResponse<CarResponseDto>.Ok(car));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CarResponseDto>>> Create([FromBody] CreateCarDto dto)
    {
        var car = await _carService.CreateAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = car.Id }, ApiResponse<CarResponseDto>.Ok(car));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CarResponseDto>>> Update(Guid id, [FromBody] UpdateCarDto dto)
    {
        var car = await _carService.UpdateAsync(id, GetUserId(), dto);
        if (car is null) return NotFound(ApiResponse<CarResponseDto>.Fail("ไม่พบรถที่ระบุ"));
        return Ok(ApiResponse<CarResponseDto>.Ok(car));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id)
    {
        var success = await _carService.DeleteAsync(id, GetUserId());
        if (!success) return NotFound(ApiResponse<object?>.Fail("ไม่พบรถที่ระบุ"));
        return Ok(ApiResponse<object?>.Ok(null, "ลบรถเรียบร้อยแล้ว"));
    }

    [HttpGet("{id:guid}/services")]
    public async Task<ActionResult<ApiResponse<List<ServiceLogResponseDto>>>> GetServiceLogs(Guid id)
    {
        var logs = await _serviceLogService.GetByCarAsync(id, GetUserId());
        return Ok(ApiResponse<List<ServiceLogResponseDto>>.Ok(logs));
    }

    // Private Helpers

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
}
