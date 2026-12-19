using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;
using System.Linq.Expressions;

namespace mvc03.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymContext _dbcontext;
        public SessionRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<bool> Any(Expression<Func<Session, bool>> predicate)
        {
            return await _dbcontext.Sessions.AnyAsync(predicate);
        }
    }
}
