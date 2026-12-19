using Microsoft.EntityFrameworkCore;
using mvc03.Context;
using mvc03.Entities;
using mvc03.Repositories.Contract;
using System.Linq.Expressions;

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

        public async Task<bool> Any(Expression<Func<Trainer, bool>> predicate)
        {
            return await _dbcontext.Trainers.AnyAsync(predicate);
        }

        public Task<int> Add(Trainer trainer)
        {
            _dbcontext.Trainers.Add(trainer);
            return _dbcontext.SaveChangesAsync();
        }

        public async Task<int> Remove(Trainer trainer)
        {
            _dbcontext.Trainers.Remove(trainer);
            return await _dbcontext.SaveChangesAsync();
        }


    }
}
