using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemDemo_02.Repsitories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository( GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Member?> GetMemberByIdWithCurrentorUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSupscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1)  )
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
                
        }

        public async Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default)
        
            => await _dbContext.Members.AsNoTracking().ToListAsync(ct);

        
    }
}
