using AutoMapper;
using mvc03.Repositories;
using mvc03.Repositories.Contract;
using mvc03.Services.Contract;
using mvc03.ViewModels.Member;
using mvc03.Entities;

namespace mvc03.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;
        private const string FolderName = "MemberPhotos";
        public MemberService(IMemberRepository memberRepository, IMapper mapper, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

   

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            //var membersVm = members.Select(m => new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()

            //});
            var membersVm = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return membersVm;
        }

        public async Task<DetailsViewModel?> GetDetailsByIdWithPlan(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            if (member is null)
                return null;

            #region Manual Mapping 
            //var memberVm = new DetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address?.Building_Number}-{member.Address?.Street}-{member.Address?.City}" ?? "No Asigned Address" ,
            //    PlanName = member.Memberships.FirstOrDefault()?.Plan?.Name,
            //    StartDate = member.Memberships.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    EndDate = member.Memberships.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    Status = member.Memberships.FirstOrDefault()?.Status
            //};
            #endregion

            // AutoMapping 
            var memberVm = _mapper.Map<DetailsViewModel>(member);   

            return memberVm;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => model.Email == m.Email))
                return false;

            if (await _memberRepository.AnyAsync(m => model.Phone == m.Phone))
                return false;

            await using var photoInputStream = model.Photo.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(photoInputStream, model.Photo.FileName, FolderName);
            if (string.IsNullOrEmpty(photo))
                return false;


            var member = _mapper.Map<Member>(model);
            member.Photo = photo;
            var result = await _memberRepository.AddAsync(member)>0 ;

            if (!result)
                _attachmentService.DeleteAsync(photo, FolderName);

            return result; 
        }

        public async Task<string?> GetPhoto(int memberId)
        {
            return await _memberRepository.GetPhoto(memberId);
        }
    }
}
