using carservice_tracker_backend.Data;
using carservice_tracker_backend.DTOs.Auth;
using carservice_tracker_backend.Helpers;
using carservice_tracker_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace carservice_tracker_backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // Dependencies
    private readonly LineAuthService _lineAuth;
    private readonly JwtService _jwt;
    private readonly AppDbContext _db;

    public AuthController(LineAuthService lineAuth, JwtService jwt, AppDbContext db)
    {
        _lineAuth = lineAuth;
        _jwt = jwt;
        _db = db;
    }

    // Public Endpoints

    [HttpPost("line/callback")]
    public async Task<ActionResult<ApiResponse<TokenResponseDto>>> LineCallback([FromBody] LineCallbackDto dto)
    {
        var accessToken = await _lineAuth.ExchangeCodeForTokenAsync(dto.Code);
        var (lineUid, displayName, pictureUrl) = await _lineAuth.GetProfileAsync(accessToken);
        var user = await _lineAuth.UpsertUserAsync(lineUid, displayName, pictureUrl);

        var token = _jwt.GenerateToken(user.Id.ToString(), user.Role);

        return Ok(ApiResponse<TokenResponseDto>.Ok(new TokenResponseDto
        {
            AccessToken = token,
            ExpiresIn = 7 * 86400
        }));
    }

    // Authorized Endpoints

    [Authorize]
    [HttpPost("logout")]
    public ActionResult<ApiResponse<object?>> Logout()
    {
        // JWT stateless — การลบ token จริงทำที่ frontend (clear cookie/localStorage)
        return Ok(ApiResponse<object?>.Ok(null, "ออกจากระบบเรียบร้อยแล้ว"));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> Me()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (userId == null) return Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == Guid.Parse(userId));
        if (user == null) return NotFound();

        return Ok(ApiResponse<UserProfileDto>.Ok(new UserProfileDto
        {
            UserId = user.Id.ToString(),
            DisplayName = user.DisplayName,
            PictureUrl = user.PictureUrl,
            Role = user.Role,
        }));
    }
}
