using mvc03.ViewModels.Trainer;

namespace mvc03.Services.Contract
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAll();
        Task<TrainerDetailsViewModel?> GetById(int id);
        Task<bool> CreateTrainer(CreateTrainerViewModel model);
        Task<bool> Remove(int id);
    }
}
