using GymMangmentSystemDemo_02.ViewModels.MemberShipViewModels;
using GymMangmentSystemDemo_02.ViewModels.PlanViewModels;

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface IMembersShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default);
    }
}
