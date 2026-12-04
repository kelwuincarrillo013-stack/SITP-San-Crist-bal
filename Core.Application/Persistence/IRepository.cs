using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>
/// Repositorio genérico sobre entidades con borrado lógico.
/// Las lecturas se sirven sin seguimiento (.AsNoTracking()) salvo que se pida
/// explícitamente seguimiento para modificar la entidad.
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    /// <summary>Lectura de solo lectura aplicando .AsNoTracking() (Fase 2, teoría 3.2).</summary>
    IQueryable<TEntity> QueryNoTracking();

    /// <summary>Lectura con seguimiento, reservada para entidades que se van a modificar.</summary>
    IQueryable<TEntity> Query();

    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    /// <summary>Borrado lógico: marca IsDeleted sin eliminar la fila.</summary>
    void Remove(TEntity entity);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
