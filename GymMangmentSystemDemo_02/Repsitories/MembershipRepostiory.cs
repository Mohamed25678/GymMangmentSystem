using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repsitories
{
    public class MembershipRepostiory : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepostiory(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {

            return await _dbContext.MemberShips.AnyAsync(predicate, ct);

        }
    }
}
