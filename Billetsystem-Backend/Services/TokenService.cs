using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Billetsystem_Backend.Models;
using Microsoft.IdentityModel.Tokens;

namespace Billetsystem_Backend.Services;

// Service til at håndtere oprettelse af JWT-token ved et vellykket login
public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // Opretter et JWT-token til den bruger, der er logget ind
    public string OpretToken(Bruger bruger)
    {
        // Definerer de brugeroplysninger, der gemmes i tokenet
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, bruger.Id.ToString()),
            new Claim(ClaimTypes.Email, bruger.Email),
        };

        // Henter den hemmelige nøgle fra konfigurationen
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        // Definerer, hvordan tokenet signeres
        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        // Opretter et token med en gyldighed på 8 timer
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        // Returnerer tokenet som en tekststreng
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}