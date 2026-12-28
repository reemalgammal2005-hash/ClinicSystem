using ClinicSystem.Context;
using ClinicSystem.Entities;
using ClinicSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicSystem.Repositories.Classes
{
    public class GenericRepository<TEntity, TKey>(ClinicDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
         async Task<IEnumerable<TEntity>> IGenericRepository<TEntity, TKey>.GetAllAsync(CancellationToken ct)
        {
            return await dbContext.Set<TEntity>() .AsNoTracking().ToListAsync(ct);
        }

        async Task<TEntity?> IGenericRepository<TEntity, TKey>.GetByIdAsync(TKey id, CancellationToken ct)
        {
            return await dbContext.Set<TEntity>().FindAsync([id!], ct);
        }


        async Task<int> IGenericRepository<TEntity, TKey>.AddAsync(TEntity entity, CancellationToken ct)
        {
             dbContext.Add(entity);
            return await SaveAsync(ct); 
        }

        async Task<int> IGenericRepository<TEntity, TKey>.UpdateAsync(TEntity entity, CancellationToken ct)
        {
            dbContext.Update(entity);
            return await SaveAsync(ct);
        }


        async Task<int> IGenericRepository<TEntity, TKey>.DeleteAsync(TEntity entity, CancellationToken ct)
        {
            dbContext.Remove(entity);
            return await SaveAsync(ct);
        }

        async Task<bool> IGenericRepository<TEntity, TKey>.AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await dbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

    }
}
