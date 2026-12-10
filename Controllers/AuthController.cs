using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlantillaExamenWeb2.Data;
using PlantillaExamenWeb2.DTOs;
using PlantillaExamenWeb2.Models;

namespace PlantillaExamenWeb2.Controllers;

// [EDITAR EN EXAMEN]: los campos del registro se ajustan en RegisterDto, User y este controlador.
[ApiController]
[Route("api/v1/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // [EDITAR EN EXAMEN]: agrega aquí los campos extra del registro y mapéalos en el new User.
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest(new { message = "Username, Email y Password son obligatorios." });
        }

        var username = dto.Username.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();

        bool usernameExists = await _context.Users
            .AnyAsync(u => u.Username == username);

        if (usernameExists)
        {
            return BadRequest(new { message = "El username ya está registrado." });
        }

        bool emailExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (emailExists)
        {
            return BadRequest(new { message = "El email ya está registrado." });
        }

        var user = new User
        {
            Username = username,
            Email = email,
            Password = dto.Password,
            State = State.Enable,
            Slug = username.ToLowerInvariant(),
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Usuario registrado correctamente.",
            id = user.Id
        });
    }

    // [EDITAR EN EXAMEN]: si el login es por email/carnet, cambia LoginDto y esta consulta.
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return Unauthorized(new { message = "Credenciales incorrectas." });
        }

        var username = dto.Username.Trim();

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.Username == username &&
            u.Password == dto.Password &&
            u.State == State.Enable);

        if (user == null)
        {
            return Unauthorized(new { message = "Usuario o contraseña incorrectos, o cuenta deshabilitada." });
        }

        var token = GenerateToken(user);

        return Ok(new
        {
            message = "Login correcto.",
            token,
            username = user.Username
        });
    }

    private string GenerateToken(User user)
    {
        var keyText = _config["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Falta Jwt:Key en appsettings.json. No se puede firmar el token.");

        if (Encoding.UTF8.GetByteCount(keyText) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key debe tener al menos 32 caracteres para HmacSha256.");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // [EDITAR EN EXAMEN]: si hay roles, agrega new Claim(ClaimTypes.Role, user.Role) y usa [Authorize(Roles = "...")].
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // [EDITAR EN EXAMEN]: Jwt:ExpireMinutes se cambia en appsettings.json, no aquí.
        var expireMinutes = _config.GetValue<int?>("Jwt:ExpireMinutes") ?? 120;
        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
