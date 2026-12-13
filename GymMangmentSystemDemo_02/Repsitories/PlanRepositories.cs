using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repsitories
{
    public class PlanRepositories:IPlanRepositoriy
    {
        private readonly GymDbContext _dbContext;

        public PlanRepositories(GymDbContext dbContext )
        {
           _dbContext = dbContext;
        }
        //private GymDbContext dbContext= new GymDbContext();
        public async Task<IEnumerable<Plan>>GetAllAsync(Expression<Func<Plan,bool>>?expression=default,CancellationToken ct = default)
        {

            IQueryable<Plan> query = _dbContext.Plans.AsNoTracking();

            if(expression is not null)
            {
                query = query.Where(expression);
            }

            var plans = await query.ToListAsync(ct);
            return plans;
        }

        public async Task<int> UpdatedAsync(CancellationToken ct)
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

        async Task<Plan?> IPlanRepositoriy.GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }
    }
}
