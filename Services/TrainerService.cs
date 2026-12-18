using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using mvc03.Repositories.Contract;
using mvc03.Services.Contract;
using mvc03.ViewModels.Trainer;

namespace mvc03.Services
{
    public class TrainerService :ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        public TrainerService (ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAll()
        {
            var trainers = await _trainerRepository.GetAll();
            var trainerViewModels =  _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerViewModels;

        }

        public async Task<TrainerDetailsViewModel?> GetById(int id)
        {
            var trainer = await _trainerRepository.GetById(id);
            if (trainer is null)
                return null;

            var trainerViewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerViewModel;
        }
    }
}
