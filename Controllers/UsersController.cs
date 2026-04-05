using BlvckDistrict.API.DTOs;
using BlvckDistrict.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BlvckDistrict.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users) => _users = users;

    private bool TryGetUserId(out int userId)
    {
        userId = 0;
        var raw =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return !string.IsNullOrEmpty(raw) && int.TryParse(raw, out userId);
    }

    // GET api/Users/me
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Missing or invalid user id in token." });

        var profile = await _users.GetProfileAsync(userId);
        return profile is null ? NotFound() : Ok(profile);
    }

    // PUT api/Users/me
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Missing or invalid user id in token." });

        var profile = await _users.UpdateProfileAsync(userId, dto);
        return profile is null ? NotFound() : Ok(profile);
    }
}
