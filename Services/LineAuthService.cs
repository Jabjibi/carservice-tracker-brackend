using System.Net.Http.Headers;
using System.Text.Json;
using carservice_tracker_backend.Data;
using carservice_tracker_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace carservice_tracker_backend.Services;

public class LineAuthService
{
    // Dependencies
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;
    private readonly AppDbContext _db;

    public LineAuthService(IHttpClientFactory httpClientFactory, IConfiguration config, AppDbContext db)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
        _db = db;
    }

    // LINE OAuth Flow

    public async Task<string> ExchangeCodeForTokenAsync(string code)
    {
        var client = _httpClientFactory.CreateClient("LineOAuth");

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["redirect_uri"] = _config["Line:CallbackUrl"]!,
            ["client_id"] = _config["Line:ClientId"]!,
            ["client_secret"] = _config["Line:ClientSecret"]!
        });

        var response = await client.PostAsync("/oauth2/v2.1/token", form);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new Exception($"LINE token exchange failed: {response.StatusCode} — {errorBody}");
        }

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }

    public async Task<(string lineUid, string displayName, string pictureUrl)> GetProfileAsync(string accessToken)
    {
        var client = _httpClientFactory.CreateClient("LineAuth");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync("/v2/profile");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        var lineUid = doc.RootElement.GetProperty("userId").GetString()!;
        var displayName = doc.RootElement.GetProperty("displayName").GetString()!;
        var pictureUrl = doc.RootElement.TryGetProperty("pictureUrl", out var pic) ? pic.GetString()! : string.Empty;

        return (lineUid, displayName, pictureUrl);
    }

    // User Persistence

    public async Task<User> UpsertUserAsync(string lineUid, string displayName, string pictureUrl)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.LineUid == lineUid);

        if (user is null)
        {
            user = new User
            {
                LineUid = lineUid,
                DisplayName = displayName,
                PictureUrl = pictureUrl,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Users.Add(user);
        }
        else
        {
            user.DisplayName = displayName;
            user.PictureUrl = pictureUrl;
            user.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return user;
    }
}
