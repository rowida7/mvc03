using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;
using System.Linq.Expressions;

namespace mvc03.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private GymContext _dbcontext = new GymContext();
        public MembershipRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate)
        {
            return await _dbcontext.Memberships.AnyAsync(predicate);
        }
    }
}
