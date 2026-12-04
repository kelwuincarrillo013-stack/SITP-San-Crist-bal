using Core.Domain.Entities;

namespace Core.Application.Security;

/// <summary>
/// Emisión de tokens stateless (Fase 3, teoría 1).
/// La firma HS256 y la clave viven en Infrastructure; aquí solo se declara el contrato
/// para que Core.Application no dependa de la librería de JWT (DIP).
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>Firma el JWT con los claims Sub, Email/Codigo, Name y Role.</summary>
    (string Token, DateTime ExpiresAtUtc) Generate(Usuario usuario);
}
