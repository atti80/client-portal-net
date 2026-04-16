using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using ClientFlow.Api.Data;
using ClientFlow.Api.DTOs;
using ClientFlow.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ClientFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(
        UserManager<AppUser> userManager,
        AppDbContext db,
        IConfiguration config)
    {
        _userManager = userManager;
        _db = db;
        _config = config;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // Create the auth user
        var appUser = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
        };

        var result = await _userManager.CreateAsync(appUser, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        // Generate org slug from name
        var slug = Regex.Replace(dto.OrgName.ToLower(), @"[^a-z0-9\s-]", "")
                        .Replace(" ", "-");

        // Check slug isn't taken
        var slugTaken = await _db.Organizations.AnyAsync(o => o.Slug == slug);
        if (slugTaken) slug = $"{slug}-{Guid.NewGuid().ToString()[..6]}";

        // Create org, user profile, and membership in one transaction
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var org = new Organization
            {
                Id = Guid.NewGuid(),
                Name = dto.OrgName,
                Slug = slug,
            };
            _db.Organizations.Add(org);

            var profile = new UserProfile
            {
                Id = appUser.Id,
                Email = dto.Email,
                FullName = dto.FullName,
            };
            _db.UserProfiles.Add(profile);

            var membership = new Membership
            {
                OrgId = org.Id,
                UserId = appUser.Id,
                Role = MemberRole.owner,
            };
            _db.Memberships.Add(membership);

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            var token = GenerateJwt(appUser, org.Id);
            return Ok(new { token, orgId = org.Id });
        }
        catch
        {
            await transaction.RollbackAsync();
            await _userManager.DeleteAsync(appUser);
            return StatusCode(500, "Registration failed. Please try again.");
        }
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var appUser = await _userManager.FindByEmailAsync(dto.Email);
        if (appUser == null) return Unauthorized("Invalid email or password.");

        var valid = await _userManager.CheckPasswordAsync(appUser, dto.Password);
        if (!valid) return Unauthorized("Invalid email or password.");

        // Get the user's org
        var membership = await _db.Memberships
            .FirstOrDefaultAsync(m => m.UserId == appUser.Id);

        if (membership == null) return Unauthorized("No organization found for this user.");

        var token = GenerateJwt(appUser, membership.OrgId);
        return Ok(new { token, orgId = membership.OrgId });
    }

    private string GenerateJwt(AppUser user, Guid orgId)
    {
        var secret = _config["Jwt:Secret"]!;
        var issuer = _config["Jwt:Issuer"]!;
        var audience = _config["Jwt:Audience"]!;
        var expiryHours = int.Parse(_config["Jwt:ExpiryHours"] ?? "24");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim("org_id", orgId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiryHours),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}