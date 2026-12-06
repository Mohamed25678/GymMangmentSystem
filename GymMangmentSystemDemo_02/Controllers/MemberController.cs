using GymMangmentSystemDemo_02.Service.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystemDemo_02.Controllers
{

    public class MemberController:Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
           _memberService = memberService;
        }
        [HttpGet]

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members =await _memberService.GetMembersAsync(ct);
            return View(members);

        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct)
        {
           
            var memberDetailsToReturn = await _memberService.GetMemberDetailsWithPlan(id, ct);
            if(memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetailsToReturn);
        }
    
    }
}
