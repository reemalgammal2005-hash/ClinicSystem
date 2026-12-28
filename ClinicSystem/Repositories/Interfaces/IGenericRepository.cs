using ClinicSystem.Entities;
using System.Linq.Expressions;

namespace ClinicSystem.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);

         public Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);

         Task<int> AddAsync(TEntity entity, CancellationToken ct = default);

        public Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);

        public Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
    }
}
