using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
      public Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct);
      public Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct);
      public Task<int> AddAsync(TEntity entity, CancellationToken ct);
      public Task<int> UpdateAsync(TEntity entity, CancellationToken ct);
      public Task<int> DeleteAsync(TEntity entity, CancellationToken ct);

    }
}
