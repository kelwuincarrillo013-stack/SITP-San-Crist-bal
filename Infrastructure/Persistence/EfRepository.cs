using Core.Application.Persistence;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core del repositorio genérico.
/// Las lecturas se resuelven con .AsNoTracking() (Fase 2, teoría 3.2) y el
/// borrado es lógico, respetando el HasQueryFilter de cada configuración.
/// </summary>
public sealed class EfRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly ApplicationDbContext _context;

    public EfRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<TEntity> QueryNoTracking() => _context.Set<TEntity>().AsNoTracking();

    public IQueryable<TEntity> Query() => _context.Set<TEntity>();

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        entity.UpdatedAtUtc = DateTime.UtcNow;
        _context.Set<TEntity>().Update(entity);
    }

    public void Remove(TEntity entity)
    {
        // Borrado lógico: la fila permanece en la tabla.
        entity.IsDeleted = true;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        _context.Set<TEntity>().Update(entity);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
