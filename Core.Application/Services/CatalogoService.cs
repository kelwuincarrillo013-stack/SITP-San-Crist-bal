using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Application.Services;

public interface ICatalogoService
{
    Task<IReadOnlyList<PuntoRedDto>> GetPuntosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FranjaHorariaDto>> GetFranjasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsuarioDto>> GetUsuariosAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Catálogos de solo lectura. Es el consumidor del repositorio genérico
/// (IRepository&lt;T&gt; / EfRepository&lt;T&gt;), cuyas consultas se sirven con .AsNoTracking().
/// </summary>
public sealed class CatalogoService : ICatalogoService
{
    private readonly IRepository<PuntoRed> _puntosRepository;
    private readonly IRepository<FranjaHoraria> _franjasRepository;
    private readonly IApplicationDbContext _context;

    public CatalogoService(
        IRepository<PuntoRed> puntosRepository,
        IRepository<FranjaHoraria> franjasRepository,
        IApplicationDbContext context)
    {
        _puntosRepository = puntosRepository;
        _franjasRepository = franjasRepository;
        _context = context;
    }

    public async Task<IReadOnlyList<PuntoRedDto>> GetPuntosAsync(CancellationToken cancellationToken = default)
    {
        var puntos = await _puntosRepository
            .QueryNoTracking()
            .OrderBy(p => p.CodigoPunto)
            .ToListAsync(cancellationToken);

        return puntos.Select(p => new PuntoRedDto(
            p.Id,
            p.CodigoPunto,
            p.Nombre,
            p.Latitud,
            p.Longitud,
            p.TipoPunto,
            p.ZonaSector,
            p.PermiteTransbordo,
            p.CapacidadAndenes,
            p.TieneControlManual)).ToList();
    }

    public async Task<IReadOnlyList<FranjaHorariaDto>> GetFranjasAsync(CancellationToken cancellationToken = default)
    {
        var franjas = await _franjasRepository
            .QueryNoTracking()
            .OrderBy(f => f.HoraInicio)
            .ToListAsync(cancellationToken);

        return franjas.Select(f => new FranjaHorariaDto(
            f.Id,
            f.CodigoFranja,
            f.HoraInicio,
            f.HoraFin,
            f.FactorMultiplicadorTrafico)).ToList();
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetUsuariosAsync(CancellationToken cancellationToken = default)
    {
        // Nunca se seleccionan PasswordHash / PasswordSalt.
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.CodigoUsuario)
            .ToListAsync(cancellationToken);

        return usuarios.Select(u => new UsuarioDto(
            u.Id,
            u.CodigoUsuario,
            u.NombreCompleto,
            u.Rol.ToString(),
            u.CodigoLicencia,
            u.RutaAsignadaId,
            u.Activo,
            u.CreatedAtUtc)).ToList();
    }
}
