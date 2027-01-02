using mvc03.Entities;
using System.Linq.Expressions;

namespace mvc03.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct);
        Task<Member?> GetByIdAsync(int id);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate);
        Task<int> AddAsync(Member member);
        Task<string?> GetPhoto(int memberId);
    }
}
