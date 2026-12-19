using mvc03.Entities;
using System.Linq.Expressions;

namespace mvc03.Repositories.Contract
{
    public interface ISessionRepository
    {
        Task<bool> Any(Expression<Func<Session, bool>> predicate);
    }
}
