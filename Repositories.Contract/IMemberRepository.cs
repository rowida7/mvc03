using mvc03.Entities;

namespace mvc03.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct);
    }
}
