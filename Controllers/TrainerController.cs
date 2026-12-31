using Microsoft.AspNetCore.Mvc;
using mvc03.Services.Contract;
using mvc03.ViewModels.Trainer;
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
        public IActionResult Create() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.CreateTrainer(model);
            if (!result)
            {
                ModelState.AddModelError("", "Cannot Add Member");
                return View(model);
            }

            TempData["successMessage"] = "Trainer Added Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit([FromRoute] int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult EditPost([FromRoute] int id)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var trainer = await _trainerService.GetById(id);
            if (trainer is null)
            {
                TempData["errorMessage"] = "Trainer is not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
                
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            var result = await _trainerService.Remove(id);
            if(!result)
                TempData["errorMessage"] = "Failed To Delete Trainer";
            else
                TempData["successsMessage"] = "Trainer Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editt([FromRoute]int id)
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Edit()
        {
            return View();
        }


    }
}
