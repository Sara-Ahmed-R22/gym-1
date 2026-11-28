using gym_1.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gym_1.Controllers
{
    public class planController : Controller
    {
        private  GymDbContext Context = new GymDbContext();
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await Context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
