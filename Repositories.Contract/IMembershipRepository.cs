using mvc03.Entities;
using System.Linq.Expressions;

namespace mvc03.Repositories.Contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate);
    }
}
