using mvc03.Entities;

namespace mvc03.Repositories.Contract
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAll();
        Task<Trainer?> GetById(int id);
    }
}
