using GymMangmentSystemDemo_02.ViewModels.PlanViewModels;

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct);

        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlanViewModel, CancellationToken ct);
        Task<bool>ToggleActivationAsync(int id, CancellationToken ct=default);
    }
}
