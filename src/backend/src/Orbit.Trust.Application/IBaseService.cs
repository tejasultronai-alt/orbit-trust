using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orbit.Trust.Application;

/// <summary>
/// Base service interface for CRUD operations.
/// </summary>
public interface IBaseService<TEntity, TKey> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity> CreateAsync(TEntity entity);
    Task<TEntity?> UpdateAsync(TKey id, TEntity entity);
    Task<bool> DeleteAsync(TKey id);
    Task<bool> ExistsAsync(TKey id);
}