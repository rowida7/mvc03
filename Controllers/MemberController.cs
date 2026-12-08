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
        

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }
    }
}
