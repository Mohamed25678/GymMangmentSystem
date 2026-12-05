using GymMangmentSystemDemo_02.Entites;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IPlanRepositoriy
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdatedAsync(CancellationToken ct);
            }
}
