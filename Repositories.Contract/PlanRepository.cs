using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;

namespace mvc03.Repositories.Contract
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
    }
}
