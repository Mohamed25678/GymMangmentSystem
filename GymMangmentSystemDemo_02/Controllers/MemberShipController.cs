using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.MemberShipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangmentSystemDemo_02.Controllers
{
    [Authorize]

    public class MemberShipController : Controller
    {
        private readonly IMembersShipService _membersShipService;

        public MemberShipController(IMembersShipService membersShipService)
        {
            _membersShipService = membersShipService;
        }
        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct)
        {
           var memberships=  await _membersShipService.GetAllMemberShipAsync(ct);
            return View(memberships);

        }

        [HttpGet]
        public async Task<IActionResult> Create(int?memberid,CancellationToken ct)
        {
            await PoularetDroDownAsync(ct);
            return View(new CreateMemberShipViewModel() { MemberId = memberid ?? 0, StartDate = DateTime.Now });

        }

        private async Task PoularetDroDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membersShipService.GetAllPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membersShipService.GetAllMembersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopularDropDownAsync(ct);
                return View(model);

            }

            var result = await _membersShipService.CreateMemberShipAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "MemberShip Cannot be created");
                await PopularDropDownAsync(ct);
                return View(model);
            }
            TempData["SuccessMesssage"] = "Membership created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Cancel(int id,CancellationToken ct)
        {
            var result = await _membersShipService.CancelMemberShipAsync(id, ct);

            if (!result)
                TempData["Errormessage"] = "Membership failed to cancel or delted";
            else
                TempData["SuccessMessage"] = "MemberShip successfully canceled";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopularDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membersShipService.GetAllPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membersShipService.GetAllMembersForDropDownAsync(ct), "Id", "Name");
        }
    }
}
