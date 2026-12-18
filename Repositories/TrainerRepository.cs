using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;

namespace mvc03.Repositories
{
    public class TrainerRepository:ITrainerRepository
    {
        private GymContext _dbcontext = new GymContext();
        public TrainerRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Trainer>> GetAll()
        {
            return await _dbcontext.Trainers.ToListAsync();
        }

        public async Task<Trainer?> GetById(int id)
        {
            return await _dbcontext.Trainers.FindAsync(id); 
        }
    }
}
