using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.MemberViewModels;
using GymMangmentSystemDemo_02.ViewModels.TranierViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;

namespace GymMangmentSystemDemo_02.Controllers
{
    [Authorize(Roles ="SuperAdmin")]


    public class TranierController : Controller
    {
        private readonly ITranierService _tranierService;

        public TranierController(ITranierService tranierService)
        {
            _tranierService = tranierService;
        }
        public async Task<IActionResult > Index(CancellationToken ct)
        {
            var tranier = await _tranierService.GetAllTranierAsync(ct);

            return View(tranier);
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult>Create(CreateTrainerViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _tranierService.CreateTrainerAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Can not Create Trainer");
            }
            TempData["SuccessMessage"] = "Trainer created Successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var trainer = await _tranierService.GetTrainerDetailsAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);


        }
        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct)
        {
            var trainer = await _tranierService.GetTrainerToUpdateAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }
        [HttpPost]
        public async Task<IActionResult>Edit(int id,TrainerToUpdateViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _tranierService.UpdateTrainerDetailsAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "This Trainer Can Not Be Update");
            return View(model);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult>Delete(int id,CancellationToken ct)
        {
            var trainer=await _tranierService.GetTrainerDetailsAsync(id,ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult>DeleteConfirmed(int id,CancellationToken ct)
        {
            var result = await _tranierService.DeleteTrainerAsync(id, ct);
            if (result)
            
                TempData["SuccessMessage"] = "Trainer delted successfully";
        
            else
            
                TempData["ErrorMessage"] = "This trainer Can not be Deleted";
                return RedirectToAction(nameof(Index));
            
        }
    }
}
