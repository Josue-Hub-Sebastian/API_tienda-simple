using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TiendaAPI.Models;

namespace TiendaAPI.Helpers;

public class JwtHelper
{
    private readonly IConfiguration _config;

    public JwtHelper(IConfiguration config)
    {
        _config = config;
    }

    public string GenerarToken(Usuario usuario)
    {
        // Verificar que la config existe
        var jwtKey = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key no configurado en appsettings.json");
        var jwtIssuer = _config["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Jwt:Issuer no configurado");
        var jwtAudience = _config["Jwt:Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience no configurado");
        var expiresStr = _config["Jwt:ExpiresInHours"] ?? "1";

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, usuario.Id ?? ""),
        new Claim(ClaimTypes.Email, usuario.Email ?? ""),
        new Claim(ClaimTypes.Name, usuario.Nombre ?? ""),
        new Claim(ClaimTypes.Role, usuario.Rol ?? "CLIENTE")
    };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(double.Parse(expiresStr)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}