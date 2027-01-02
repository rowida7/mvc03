using Microsoft.AspNetCore.Mvc;
using mvc03.Services.Contract;
using mvc03.ViewModels.Member;

namespace mvc03.Controllers
{
    public class MemberController :Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService) 
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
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

        [HttpGet]
        public IActionResult Create() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model);
            if(!result)
            {
                ModelState.AddModelError("", "Cannot Add Member");
                return View(model);
            }

            TempData["successMessage"] = "Member Added Successfully";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Picture(int id)
        {
            var photo = await _memberService.GetPhoto(id);
            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "MemberPhotos");

            if (file is null)
                return NotFound();

            return File(file.Value.stream, file.Value.contentType);
        }
    }
}
