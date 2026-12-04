namespace Core.Application.Security;

/// <summary>
/// Contrato de hasheo de credenciales (Fase 3).
/// Jamás se compara ni se persiste la contraseña en texto plano.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Genera el par hash + salt aleatorio para una contraseña.</summary>
    (string Hash, string Salt) HashPassword(string password);

    /// <summary>Verifica una contraseña en claro contra el hash almacenado.</summary>
    bool Verify(string password, string hash, string salt);
}
