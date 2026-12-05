using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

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
        public async Task<IEnumerable<Plan>>GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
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
