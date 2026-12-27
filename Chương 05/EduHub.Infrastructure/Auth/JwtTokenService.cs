using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EduHub.Infrastructure.Auth;

public class JwtTokenService(IConfiguration config, TimeProvider clock) : ITokenService
{
    public int ExpiresInSeconds => (int.TryParse(config["JwtSettings:ExpiryMinutes"], out var m) ? m : 60) * 60;
    public int RefreshTokenDays => int.TryParse(config["JwtSettings:RefreshTokenDays"], out var d) ? d : 7;

    public string GenerateAccessToken(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        var secret = config["JwtSettings:Secret"];
        if (string.IsNullOrEmpty(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("JwtSettings:Secret phải có độ dài tối thiểu 32 byte.");

        var issuer = config["JwtSettings:Issuer"];
        var audience = config["JwtSettings:Audience"];

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, account.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, account.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in account.Roles)
            claims.Add(new Claim("role", role));

        foreach (var claim in account.Claims)
            claims.Add(new Claim(claim.Type, claim.Value));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddSeconds(ExpiresInSeconds);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
