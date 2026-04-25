using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShippingCalc.Application.Interfaces;
using ShippingCalc.Domain.DTOs;
using ShippingCalc.Domain.Interfaces;

namespace ShippingCalc.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAdminUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IAdminUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);
        if (user == null)
            return null;

        bool passwordOk = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!passwordOk)
            return null;

        var jwtSection = _configuration.GetSection("JwtSettings");
        string secretKey = jwtSection["SecretKey"]!;
        string issuer = jwtSection["Issuer"]!;
        string audience = jwtSection["Audience"]!;
        int hours = int.Parse(jwtSection["ExpirationInHours"] ?? "24");
        DateTime expiration = DateTime.UtcNow.AddHours(hours);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );

        var resultado = new LoginResponseDto();
        resultado.Token = new JwtSecurityTokenHandler().WriteToken(token);
        resultado.Expiration = expiration;

        return resultado;
    }
}
