using GymMangmentSystemDemo_02.ViewModels.MemberViewModels;

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?>GetMemberDetailsWithPlan(int id, CancellationToken ct = default);
    }
}
