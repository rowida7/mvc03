using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;

namespace mvc03.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymContext _dbcontext;
        public  MemberRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct)
        {
            return await _dbcontext.Members.AsNoTracking().ToArrayAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await _dbcontext.Members.AsNoTracking()
                .Include(m=>m.Memberships.Where(ms=>ms.EndDate> DateTime.Now).OrderBy(ms=>ms.StartDate).Take(1))
                .ThenInclude(ms=>ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
