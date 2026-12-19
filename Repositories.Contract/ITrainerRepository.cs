using mvc03.Entities;
using System.Linq.Expressions;

namespace mvc03.Repositories.Contract
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAll();
        Task<Trainer?> GetById(int id);
        Task<bool> Any(Expression<Func<Trainer, bool>> predicate);
        Task<int> Add(Trainer trainer);
        Task<int> Remove(Trainer trainer);
    }
}
