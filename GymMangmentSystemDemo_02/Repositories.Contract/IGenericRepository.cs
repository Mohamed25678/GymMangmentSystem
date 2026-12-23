using GymMangmentSystemDemo_02.Entites;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IGenericRepository<TEntity> where TEntity:BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct);
        Task<bool> ANyASync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<TEntity, bool>>? expression = default, CancellationToken ct = default);
        public  Task<int> UpdateAsync(CancellationToken ct = default);

        public Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);

    }
}
