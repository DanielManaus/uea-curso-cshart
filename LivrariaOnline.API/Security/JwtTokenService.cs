using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Application.Interfaces.Auth;
using LivrariaOnline.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace LivrariaOnline.API.Security;

public class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public AuthResponse Generate(User user)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "LivrariaOnline";
        var audience = configuration["Jwt:Audience"] ?? "LivrariaOnline";
        var secret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret nao configurado.");
        var expiresInMinutes = configuration.GetValue("Jwt:ExpiresInMinutes", 120);
        var expiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponse
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}
