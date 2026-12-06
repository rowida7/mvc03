using AspNetCoreGeneratedDocument;
using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;

namespace mvc03.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private GymContext _dbcontext = new GymContext();
        public PlanRepository(GymContext dbcontext ){
            _dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Plan>> GetAll(CancellationToken ct)
        {
           return await _dbcontext.Plans.ToListAsync(ct);
        }

        public async Task<Plan?> GetById(int id, CancellationToken ct)
        {
            return await _dbcontext.Plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
               return await _dbcontext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
           

        }
    }
}
