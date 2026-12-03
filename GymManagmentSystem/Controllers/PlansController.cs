using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entites;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlansController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var planViewModels = plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if(plan == null || !plan.IsActive)
            {
                //TODO : Pop Up handeling
                return RedirectToAction(nameof(Index));
            }
            var flag = await  _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //TODO : Pop Up handeling
                return RedirectToAction(nameof(Index));
            }

            // Plan --> Casting --> EditPlanViewModl
            // Mapping

            var planViewModel = new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(planViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct)
        {
            // Here check Data
            // Server Side validation
            if (!ModelState.IsValid) return View(plan);
            var planFromDb = await _planRepository.GetPlanByIdAsync(id, ct);
            if (planFromDb == null || !planFromDb.IsActive)
            {
                //TODO : Pop Up handeling
                return RedirectToAction(nameof(Index));
            }
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //TODO : Pop Up handeling
                return RedirectToAction(nameof(Index));
            }

            planFromDb.Price = plan.Price;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.Description = plan.Description;
            planFromDb.UpdatedAt = DateTime.Now;
            // Apply Updates 
            if (await _planRepository.UpdateAsync(ct) > 0)
            {
                //TODO : Pop Up handeling
                return RedirectToAction(nameof(Index));
            }
        
            ModelState.AddModelError(string.Empty, "Failed to Edit Plan");
            return View(plan);
        }
    }
}
