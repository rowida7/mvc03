using Microsoft.AspNetCore.Mvc;
using mvc03.Entities;
using mvc03.Repositories;
using mvc03.Repositories.Contract;
using mvc03.Services.Contract;
using mvc03.ViewModels.Plan;

namespace mvc03.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllAsync(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetToUpdateAsync(id, ct);

            if (plan is null)
            {
                TempData["errorMsg"] = "This Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["successMsg"] = "Updated Sucessfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["errorMsg"] = "Failed To Update It Has Active Members Or Inactive Plan"; 
                return View(updatedPlan);
            }

        }



        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["successMsg"] = "Plan activity changed";
            else
                TempData["errorMsg"] = "Failed to change activity of plan";

            return RedirectToAction(nameof(Index));
        }

    }
}
