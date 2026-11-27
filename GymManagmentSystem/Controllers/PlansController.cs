using GymManagmentSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlansController : Controller
    {
        public IActionResult Test()
        {
            return View();
        }

        // List Of Pland Using Razor Pages
        public async Task<IActionResult> Index()
        {
            using GymDbContext context = new GymDbContext();
            var plans = await context.Plans.ToListAsync();
            return View(plans); // Passing Plans to View 
        }
    }
}
