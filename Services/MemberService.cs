using mvc03.Repositories;
using mvc03.Repositories.Contract;
using mvc03.Services.Contract;
using mvc03.ViewModels.Member;

namespace mvc03.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var membersVm = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
    
            });

            return membersVm;
        }

        public async Task<DetailsViewModel?> GetDetailsByIdWithPlan(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            if (member is null)
                return null;

            var memberVm = new DetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address?.Building_Number}-{member.Address?.Street}-{member.Address?.City}" ,
                PlanName = member.Memberships.FirstOrDefault()?.Plan?.Name,
                StartDate = member.Memberships.FirstOrDefault()?.StartDate.ToShortDateString(),
                EndDate = member.Memberships.FirstOrDefault()?.EndDate.ToShortDateString(),
                Status = member.Memberships.FirstOrDefault()?.Status
            };

            return memberVm;
        }
    }
}
