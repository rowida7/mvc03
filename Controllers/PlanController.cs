using Microsoft.AspNetCore.Mvc;
using mvc03.Entities;
using mvc03.Repositories.Contract;

namespace mvc03.Controllers
{
    public class PlanController :Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAll(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetById(id,ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == plan.Id);
            if (hasActiveMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id ,Plan updatedPlan, CancellationToken ct)
        {

            var plan = await _planRepository.GetById(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == plan.Id);
            if (hasActiveMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            plan.Name = updatedPlan.Name;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) >0;
            if (result)
            {
                TempData["successMsg"] = "Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["errorMsg"] = "Can Update This Plan";
                return View(updatedPlan);
            }
          
        }
        

        }

    }

