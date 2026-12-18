using Microsoft.AspNetCore.Mvc;
using mvc03.Services.Contract;
namespace mvc03.Controllers
{
    public class TrainerController :Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var trainersViewModel= await _trainerService.GetAll();
            return View(trainersViewModel);
        }

        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var trainer = await _trainerService.GetById(id);
            if(trainer is null)
            {
                TempData["errorMsg"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryTokenAttribute]
        public IActionResult CreatePost()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }

        [HttpPost]
        public IActionResult EditPost()
        {
            return View();
        }

    }
}
