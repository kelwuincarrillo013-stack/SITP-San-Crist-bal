namespace Core.Application.Configuration;

/// <summary>
/// Opciones JWT leídas de appsettings.json → JwtSettings.
/// La clave secreta debe tener 32 caracteres o más para firmar con HMAC-SHA256
/// (Guía de Pizarrón, Fase 3: "Clave JWT ≥ 32 caracteres").
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 15;
}
