using System.Text;
using System.Text.Json;
using Core.Application;
using Core.Application.Configuration;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Presentation.Api.Middlewares;

// ── Variables de entorno (.env) ──────────────────────────────────────────────
// Se carga ANTES de WebApplication.CreateBuilder para que las claves del .env
// (ConnectionStrings__DefaultConnection, etc.) se registren como variables de
// entorno del proceso y sobrescriban appsettings.json en el IConfiguration.
// Se busca el .env subiendo desde el directorio de trabajo y desde el del
// ensamblado, de modo que funcione igual con `dotnet run`, con `dotnet ef`
// (que ejecuta este Main en tiempo de diseño) y desde Visual Studio.
string? envFile = null;

foreach (var root in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
{
    for (var dir = new DirectoryInfo(root); dir is not null; dir = dir.Parent)
    {
        var candidate = Path.Combine(dir.FullName, ".env");
        if (File.Exists(candidate))
        {
            envFile = candidate;
            break;
        }
    }

    if (envFile is not null)
    {
        break;
    }
}

if (envFile is not null)
{
    DotNetEnv.Env.Load(envFile);
}

var builder = WebApplication.CreateBuilder(args);

// ── Capa de presentación ─────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Soporte RFC 7807 para los errores de validación que emiten los controladores.
builder.Services.AddProblemDetails();

// ── Capas de aplicación e infraestructura ────────────────────────────────────
// Servicios de negocio + validadores FluentValidation (Scoped).
builder.Services.AddApplication();

// EF Core 10 + PostgreSQL 15 + repositorios genéricos (Scoped).
builder.Services.AddPersistence(builder.Configuration);

// Emisión de JWT (HS256).
builder.Services.AddInfrastructure(builder.Configuration);

// ── Autenticación stateless (Fase 3) ─────────────────────────────────────────
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("Falta la sección 'JwtSettings' en appsettings.json.");

if (string.IsNullOrWhiteSpace(jwtSettings.Key) || jwtSettings.Key.Length < 32)
{
    throw new InvalidOperationException("JwtSettings:Key debe tener al menos 32 caracteres.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateLifetime = true,
            // Sin tolerancia: un token expirado responde 401 de inmediato.
            ClockSkew = TimeSpan.Zero
        };
    });

// RBAC: los claims de rol del token alimentan [Authorize(Roles = "...")].
builder.Services.AddAuthorization();

var app = builder.Build();

// ── Pipeline HTTP ────────────────────────────────────────────────────────────
// 1. Guardia global: siempre primero, antes de autenticación y de MapControllers.
app.UseMiddleware<ExceptionMiddleware>();

// 2. Los códigos generados por el propio pipeline (404 de routing, 401 de
//    autenticación y 403 de autorización) no lanzan excepción, así que necesitan
//    esta página de estado para responder también con application/problem+json.
app.UseStatusCodePages(async context =>
{
    var http = context.HttpContext;
    var status = http.Response.StatusCode;

    // Si ExceptionMiddleware ya escribió el cuerpo, no se toca nada.
    if (http.Response.HasStarted || http.Response.ContentType is not null)
    {
        return;
    }

    var (title, detail) = status switch
    {
        StatusCodes.Status400BadRequest =>
            ("Solicitud inválida", "La petición no cumple las reglas de validación."),
        StatusCodes.Status401Unauthorized =>
            ("No autorizado", "Se requiere un token JWT válido para acceder a este recurso."),
        StatusCodes.Status403Forbidden =>
            ("Acceso prohibido", "El rol autenticado no tiene permisos para esta operación."),
        StatusCodes.Status404NotFound =>
            ("Recurso no encontrado", "No existe el recurso solicitado o la ruta indicada."),
        StatusCodes.Status405MethodNotAllowed =>
            ("Método no permitido", "El método HTTP no está soportado por este recurso."),
        _ => ("Error", $"La solicitud no pudo completarse (código {status}).")
    };

    http.Response.ContentType = "application/problem+json";

    var payload = JsonSerializer.Serialize(new Dictionary<string, object?>
    {
        ["type"] = $"https://httpstatuses.com/{status}",
        ["title"] = title,
        ["status"] = status,
        ["detail"] = detail,
        ["instance"] = http.Request.Path.Value,
        ["traceId"] = http.TraceIdentifier
    }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    await http.Response.WriteAsync(payload, http.RequestAborted);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 2. Orden obligatorio: UseAuthentication() SIEMPRE antes de UseAuthorization().
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
