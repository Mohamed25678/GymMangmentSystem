using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public async Task<bool> ANyASync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);

            return await SaveAllAsync();
        }

  

        public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, ct)
                 : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync();
        }

        private async Task<int> SaveAllAsync()
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAllAsync();
        }
    }
}
