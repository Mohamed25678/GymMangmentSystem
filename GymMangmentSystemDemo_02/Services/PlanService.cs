using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Repsitories;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.PlanViewModels;

namespace GymMangmentSystemDemo_02.Services
{
    public class PlanService : IPlanService 
    {
        private readonly IPlanRepositoriy _planRepositoriy;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepositoriy planRepositoriy,IMembershipRepository membershipRepository)
        {
            _planRepositoriy = planRepositoriy;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct) { 
        
    
            var plans = await _planRepositoriy.GetAllAsync(ct:ct);


            var PlanViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return PlanViewModels;
        }

             

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepositoriy.GetByIdAsync(id, ct);


            if (plan is null || !plan.IsActive)
                return null;


            if (await HasCurrentActiveMemberSHipAsync(id,ct))

                return null;

            var planToUpdate = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return planToUpdate;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan=await _planRepositoriy.GetByIdAsync(planId, ct);
            if(plan is null||(plan.IsActive && await HasCurrentActiveMemberSHipAsync(planId, ct)))
            
                return false;
                plan.IsActive = !plan.IsActive;

                plan.UpdatedAt = DateTime.Now;

            return await _planRepositoriy.UpdatedAsync(ct) > 0;


        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct)
        {
            var plan = await _planRepositoriy.GetByIdAsync(id, ct);
             

            if (plan is null || !plan.IsActive)
            {
                return false;
            }


            if (await HasCurrentActiveMemberSHipAsync(id,ct))
            
                return false;


            plan.Price = updatePlan.Price;
            plan.Description = updatePlan.Description;
                plan.DurationDays = updatePlan.DurationDays;

            plan.UpdatedAt = DateTime.Now;
            

            var result = await _planRepositoriy.UpdatedAsync(ct) > 0;
            return result;

        }

        private async Task<bool> HasCurrentActiveMemberSHipAsync(int planId,CancellationToken ct)
        {
            var hasActiveMemberships = await _membershipRepository.ANyASync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            return hasActiveMemberships;
        }
    }
}
