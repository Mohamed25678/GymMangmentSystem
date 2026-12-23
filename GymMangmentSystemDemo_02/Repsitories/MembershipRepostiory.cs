using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repsitories
{
    public class MembershipRepostiory : GenericRepository<MemberShip>,IMembershipRepository
    {
       

        public MembershipRepostiory(GymDbContext dbContext):base(dbContext)
        {
            
        }


        public async Task<IEnumerable<MemberShip>> GetAllMeberShipsWithPlanAsync(CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .OrderBy(ms=>ms.StartDate)
                .ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestMemberShipEndDate(int memberid, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
                 .Where(ms => ms.MemberId == memberid && ms.EndDate > DateTime.Now)
                 .MaxAsync(ms =>(DateTime?) ms.EndDate);
        }
    }
}
