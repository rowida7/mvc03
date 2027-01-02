using mvc03.ViewModels.Member;

namespace mvc03.Services.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct); 
        Task<DetailsViewModel> GetDetailsByIdWithPlan(int id);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model);
        Task<string?> GetPhoto(int memberId);
    }
}
