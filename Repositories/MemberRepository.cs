using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;

namespace mvc03.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymContext _dbontext;
        public  MemberRepository(GymContext dbcontext)
        {
            _dbontext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct)
        {
            return await _dbontext.Members.AsNoTracking().ToArrayAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dbontext.Members.AsNoTracking()
                .Include(m=>m.Memberships)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
