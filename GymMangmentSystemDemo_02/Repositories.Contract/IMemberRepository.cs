using GymMangmentSystemDemo_02.Entites;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentorUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);
    }
}
