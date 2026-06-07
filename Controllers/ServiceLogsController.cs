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
[Route("api/services")]
public class ServiceLogsController : ControllerBase
{
    // Dependencies
    private readonly ServiceLogService _serviceLogService;

    public ServiceLogsController(ServiceLogService serviceLogService)
    {
        _serviceLogService = serviceLogService;
    }

    // Endpoints

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ServiceLogResponseDto>>> GetById(Guid id)
    {
        var log = await _serviceLogService.GetByIdAsync(id, GetUserId());
        if (log is null) return NotFound(ApiResponse<ServiceLogResponseDto>.Fail("ไม่พบประวัติซ่อมที่ระบุ"));
        return Ok(ApiResponse<ServiceLogResponseDto>.Ok(log));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ServiceLogResponseDto>>> Create([FromBody] CreateServiceLogDto dto)
    {
        var log = await _serviceLogService.CreateAsync(GetUserId(), dto);
        if (log is null) return NotFound(ApiResponse<ServiceLogResponseDto>.Fail("ไม่พบรถที่ระบุ"));
        return CreatedAtAction(nameof(GetById), new { id = log.Id }, ApiResponse<ServiceLogResponseDto>.Ok(log));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ServiceLogResponseDto>>> Update(Guid id, [FromBody] CreateServiceLogDto dto)
    {
        var log = await _serviceLogService.UpdateAsync(id, GetUserId(), dto);
        if (log is null) return NotFound(ApiResponse<ServiceLogResponseDto>.Fail("ไม่พบประวัติซ่อมที่ระบุ"));
        return Ok(ApiResponse<ServiceLogResponseDto>.Ok(log));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id)
    {
        var success = await _serviceLogService.DeleteAsync(id, GetUserId());
        if (!success) return NotFound(ApiResponse<object?>.Fail("ไม่พบประวัติซ่อมที่ระบุ"));
        return Ok(ApiResponse<object?>.Ok(null, "ลบประวัติซ่อมเรียบร้อยแล้ว"));
    }

    // Private Helpers

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
}
