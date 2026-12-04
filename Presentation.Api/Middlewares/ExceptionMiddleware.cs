using System.Text.Json;
using FluentValidation;

namespace Presentation.Api.Middlewares;

/// <summary>
/// Middleware global de excepciones (Fase 1, teoría 4).
/// Se registra con app.UseMiddleware&lt;ExceptionMiddleware&gt;() al inicio del pipeline,
/// antes de UseAuthentication / UseAuthorization / MapControllers, y transforma
/// cualquier fallo inesperado en una respuesta RFC 7807 con el Content-Type
/// exacto application/problem+json, ocultando los Stack Traces en producción.
/// </summary>
public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            // Falla de FluentValidation (400) con el detalle campo a campo.
            _logger.LogWarning(ex, "Validación fallida: {Message}", ex.Message);
            await HandleAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Error de validación",
                "Los datos enviados no cumplen las reglas de validación.",
                ex.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage }));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Recurso no encontrado: {Message}", ex.Message);
            await HandleAsync(
                context,
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Acceso no autorizado: {Message}", ex.Message);
            await HandleAsync(
                context,
                StatusCodes.Status401Unauthorized,
                "No autorizado",
                ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // Reglas de negocio de la capa Application (duplicados, estados, secuencias).
            _logger.LogWarning(ex, "Operación inválida: {Message}", ex.Message);
            await HandleAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                ex.Message);
        }
        catch (BadHttpRequestException ex)
        {
            _logger.LogWarning(ex, "Petición malformada: {Message}", ex.Message);
            await HandleAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crítico interno no controlado en el servidor.");
            await HandleAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                "Ocurrió un error inesperado al procesar la solicitud.");
        }
    }

    private static async Task HandleAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        IDictionary<string, string[]>? errors = null)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        // Content-Type explícito: la norma exige application/problem+json.
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new Dictionary<string, object?>
        {
            ["type"] = $"https://httpstatuses.com/{statusCode}",
            ["title"] = title,
            ["status"] = statusCode,
            ["detail"] = detail,
            ["instance"] = context.Request.Path.Value,
            ["traceId"] = context.TraceIdentifier
        };

        if (errors is { Count: > 0 })
        {
            problem["errors"] = errors;
        }

        var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json, context.RequestAborted);
    }
}
