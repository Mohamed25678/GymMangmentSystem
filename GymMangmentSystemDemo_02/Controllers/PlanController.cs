using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Repsitories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemDemo_02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositoriy planRepositoriy;
        private readonly IMembershipRepository membershipRepository;

        public PlanController(IPlanRepositoriy planRepositoriy,IMembershipRepository membershipRepository)
        {
            this.planRepositoriy = planRepositoriy;
            this.membershipRepository = membershipRepository;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
      

            var plans = await  planRepositoriy.GetAllAsync(ct);
            return View(plans); 

        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await planRepositoriy.GetByIdAsync(id, ct);


            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Updated Because either not Active Memberships";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships = await membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now,ct);

            if (hasActiveMemberships)
            {
                return RedirectToAction(nameof(Index));
            }



            return View(plan);
        }








        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
