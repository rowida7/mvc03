using Microsoft.AspNetCore.Mvc;

namespace mvc03.Controllers
{
    public class PlanController :Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
