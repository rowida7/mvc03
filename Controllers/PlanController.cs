using Microsoft.AspNetCore.Mvc;
using mvc03.Repositories;

namespace mvc03.Controllers
{
    public class PlanController :Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAll(ct);
            return View(plans);
        }
    }
}
