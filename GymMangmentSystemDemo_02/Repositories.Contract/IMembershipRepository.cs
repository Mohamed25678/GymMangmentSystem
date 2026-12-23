using GymMangmentSystemDemo_02.Entites;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {
       

        Task<IEnumerable<MemberShip>> GetAllMeberShipsWithPlanAsync(CancellationToken ct = default);
        Task<DateTime?> GetLatestMemberShipEndDate(int memberid, CancellationToken ct = default);
       
    }
}
