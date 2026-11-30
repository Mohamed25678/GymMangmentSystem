using GymMangmentSystemDemo_02.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemDemo_02.Controllers
{
    public class PlanController : Controller
    {

        private GymDbContext dbContext = new GymDbContext();


        public async Task<IActionResult> Index()
        {
            var plans = await dbContext .Plans.ToListAsync();
            return View(plans);


        }








        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
