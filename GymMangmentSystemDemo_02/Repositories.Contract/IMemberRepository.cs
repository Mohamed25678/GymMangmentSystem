using GymMangmentSystemDemo_02.Entites;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentorUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);
        Task<bool> ANyASync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> AddAsync(Member member, CancellationToken ct = default);

        Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate,bool tracking=false,CancellationToken ct=default );
        Task<int> UpdateMemberAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Member member, CancellationToken ct = default);

    }
}
