using Microsoft.AspNetCore.Mvc;
using mvc03.Services.Contract;

namespace mvc03.Controllers
{
    public class MemberController :Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService) 
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var member = await _memberService.GetDetailsByIdWithPlan(id);
            if(member is null)
            {
                TempData["errorMsg"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public IActionResult Create() => View();
    }
}
