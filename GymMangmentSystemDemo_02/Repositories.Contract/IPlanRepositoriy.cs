using GymMangmentSystemDemo_02.Entites;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IPlanRepositoriy
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>?expression=default,CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdatedAsync(CancellationToken ct);
            }
}
