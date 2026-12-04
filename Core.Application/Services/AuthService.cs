using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Application.Security;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Application.Services;

/// <summary>
/// Autenticación stateless: no guarda sesiones en memoria; solo verifica el hash
/// y firma el token (Fase 3, pipeline paso 1 y 2).
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IValidator<LoginRequest> _validator;

    public AuthService(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IValidator<LoginRequest> validator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _validator = validator;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        // (3) Inspector de carga: forma del DTO validada por FluentValidation.
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        // Lectura sin seguimiento: no se va a modificar el usuario.
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.CodigoUsuario == request.CodigoUsuario,
                cancellationToken);

        // Mismo mensaje para "no existe" y "contraseña incorrecta": no se filtra la existencia.
        if (usuario is null || !usuario.Activo)
        {
            throw new UnauthorizedAccessException("Código de usuario o contraseña incorrectos.");
        }

        // (4) Jefe de sala: el servicio valida el estado real en BD contra el hash.
        if (!_passwordHasher.Verify(request.Password, usuario.PasswordHash, usuario.PasswordSalt))
        {
            throw new UnauthorizedAccessException("Código de usuario o contraseña incorrectos.");
        }

        var (token, expiresAtUtc) = _tokenGenerator.Generate(usuario);

        return new AuthResponse(
            token,
            usuario.CodigoUsuario,
            usuario.NombreCompleto,
            usuario.Rol.ToString(),
            expiresAtUtc);
    }
}
