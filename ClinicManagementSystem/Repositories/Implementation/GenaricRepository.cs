using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Implementation
{
    public class GenaricRepository<TEntity, TKey>(ClinicDbContext dbContext) : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct)
        {
           dbContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct)
        {
            
           dbContext.Remove(entity);
            return await SaveAsync(ct);

        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct)
        {
          return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct)
        {
           return await dbContext.Set<TEntity>().FindAsync( id , ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct)
        {
              dbContext.Update(entity);
            return await SaveAsync(ct);
        }


        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);

            }
            catch(Exception ex)
            {
               Console.WriteLine($"Error saving changes: {ex.Message}");
                throw;
            }   
        }
    }
}
