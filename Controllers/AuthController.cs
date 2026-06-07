using carservice_tracker_backend.DTOs.Auth;
using carservice_tracker_backend.Helpers;
using carservice_tracker_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    public AuthController(LineAuthService lineAuth, JwtService jwt)
    {
        _lineAuth = lineAuth;
        _jwt = jwt;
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
    [HttpGet("me")]
    public ActionResult<ApiResponse<object>> Me()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Ok(ApiResponse<object>.Ok(new { userId }));
    }
}
