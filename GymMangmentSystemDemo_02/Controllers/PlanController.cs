using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Repsitories;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemDemo_02.Controllers
{
    [Authorize(Roles ="SuperAdmin")]

    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }           
         


        public async Task<IActionResult> Index(CancellationToken ct)
        {
      
            var planViewModels = await _planService.GetAllPlansAsync(ct);


            return View(planViewModels);

        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
           var planToUpdate = await _planService.GetPlanToUpdateAsync(id, ct);
            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(planToUpdate  );
        }

        //[ValidateAntiForgeryToken]
        [HttpPost]


        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatePlan, CancellationToken ct)
        {

            if (!ModelState.IsValid)
            {
                return View(UpdatePlan);
            }


            var result = await _planService.UpdatePlanAsync(id, UpdatePlan, ct);

            if (result)
                {
                    TempData["SuccessMessage"] = "Plan Updated Successfully"; 
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                ModelState.AddModelError("", "Plan Cannot be Updeted ");
                    return View(UpdatePlan);
                }

            }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Activity Chamged";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Activity Cannot be Changed";
            }
            return
                RedirectToAction(nameof(Index));

        }










        public IActionResult IndexTest()
        {
            return View();
        }

    }
}
