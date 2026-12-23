using GymMangmentSystemDemo_02.Entites;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
       
        Task<Member?> GetMemberByIdWithCurrentorUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);
        

    }
}
