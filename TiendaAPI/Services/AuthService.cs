using MongoDB.Driver;
using TiendaAPI.DTOs;
using TiendaAPI.Helpers;
using TiendaAPI.Models;
using TiendaAPI.Settings;

namespace TiendaAPI.Services;

public class AuthService
{
    private readonly IMongoCollection<Usuario> _usuarios;
    private readonly JwtHelper _jwtHelper;

    public AuthService(IConfiguration config, JwtHelper jwtHelper)
    {
        var settings = config.GetSection("MongoDB").Get<MongoSettings>()!;
        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        _usuarios = db.GetCollection<Usuario>("usuarios");
        _jwtHelper = jwtHelper;
    }

    public async Task<string?> Login(LoginDTO dto)
    {
        var usuario = await _usuarios
            .Find(u => u.Email == dto.Email && u.Activo)
            .FirstOrDefaultAsync();

        if (usuario == null || usuario.Id == null) return null;
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, usuario.Password)) return null;

        return _jwtHelper.GenerarToken(usuario);
    }

    public async Task<string?> Registrar(RegisterDTO dto)
    {
        // Verificar email único
        var existe = await _usuarios
            .Find(u => u.Email == dto.Email)
            .AnyAsync();

        if (existe) return null;

        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        await _usuarios.InsertOneAsync(usuario);

        // ⭐ Después del insert, MongoDB llena el Id en el objeto
        // Pero por si acaso lo buscamos de nuevo para asegurarnos
        var usuarioGuardado = await _usuarios
            .Find(u => u.Email == dto.Email)
            .FirstOrDefaultAsync();

        if (usuarioGuardado?.Id == null) return null;

        return _jwtHelper.GenerarToken(usuarioGuardado);
    }
}