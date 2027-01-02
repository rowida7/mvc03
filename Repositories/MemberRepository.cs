using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;
using System.Linq.Expressions;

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

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate)
        {
            return await _dbcontext.Members.AnyAsync(predicate);
        }

        public async Task<int> AddAsync(Member member)
        {
            _dbcontext.Members.Add(member);
            return await _dbcontext.SaveChangesAsync();
        }

        public async Task<string?> GetPhoto(int memberId)
        {
            return await _dbcontext.Members.AsNoTracking()
                .Where(m => m.Id == memberId)
                .Select(m => m.Photo)
                .FirstOrDefaultAsync();

        }
    }
}
