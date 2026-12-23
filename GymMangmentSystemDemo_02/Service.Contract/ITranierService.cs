using GymMangmentSystemDemo_02.ViewModels.MemberViewModels;
using GymMangmentSystemDemo_02.ViewModels.TranierViewModels;

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface ITranierService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTranierAsync(CancellationToken ct = default);

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerid, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerid, CancellationToken ct = default);
        Task<bool> UpdateTrainerDetailsAsync(int traiterid, TrainerToUpdateViewModel model, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int trainerid, CancellationToken ct = default);
    }
}
