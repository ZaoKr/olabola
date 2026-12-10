using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlantillaExamenWeb2.Data;

// [EDITAR EN EXAMEN]: normalmente NO se toca; solo quítalo si el examen exige DateTime.UtcNow y columnas timestamptz.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// [EDITAR EN EXAMEN]: la cadena de conexión se cambia en appsettings.json, NO aquí.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Falta ConnectionStrings:DefaultConnection en appsettings.json. " +
        "Sin cadena de conexión la API no puede hablar con PostgreSQL.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// [EDITAR EN EXAMEN]: Key, Issuer, Audience y ExpireMinutes se cambian en appsettings.json, no aquí.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Falta Jwt:Key en appsettings.json. Sin clave no se pueden firmar los tokens.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "Falta Jwt:Issuer en appsettings.json. El token debe indicar quién lo emitió.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "Falta Jwt:Audience en appsettings.json. El token debe indicar para quién es.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key debe tener al menos 32 caracteres (256 bits) para HmacSha256. " +
        "Ejemplo: 'PlantillaExamenWeb2_ClaveSecreta_UPDS_2026_32chars!'.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,

        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// [EDITAR EN EXAMEN]: NO muevas UseAuthentication, UseAuthorization ni MapControllers; este orden ya es correcto.
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
