using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TherapistChatAPI.Application.Interfaces;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;

namespace TherapistChatAPI.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IConfiguration _configuration;

    public AdminService(IAdminRepository adminRepository, IConfiguration configuration)
    {
        _adminRepository = adminRepository;
        _configuration = configuration;
    }

    public async Task<string> AuthenticateAsync(string username, string password)
    {
        var admin = await _adminRepository.GetAdminByUsernameAsync(username);
        if (admin == null || !admin.IsActive || !VerifyPassword(password, admin.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        await _adminRepository.UpdateLastLoginAsync(admin.Id);

        return GenerateJwtToken(admin);
    }

    public async Task<Admin?> GetAdminByIdAsync(Guid adminId)
    {
        return await _adminRepository.GetByIdAsync(adminId);
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"] ?? "your-secret-key-here");
            
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<Guid> GetAdminIdFromTokenAsync(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);
        var adminIdClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "adminId");
        
        if (adminIdClaim == null || !Guid.TryParse(adminIdClaim.Value, out var adminId))
        {
            throw new UnauthorizedAccessException("Invalid token");
        }

        return adminId;
    }

    private string GenerateJwtToken(Admin admin)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"] ?? "your-secret-key-here");
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("adminId", admin.Id.ToString()),
                new Claim("username", admin.Username),
                new Claim("email", admin.Email)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        // Simple hash verification - in production, use proper password hashing like BCrypt
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var hashedPassword = Convert.ToBase64String(hashedBytes);
        return hashedPassword == hash;
    }

    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}




