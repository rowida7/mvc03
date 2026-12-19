using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using mvc03.Entities;
using mvc03.Repositories;
using mvc03.Repositories.Contract;
using mvc03.Services.Contract;
using mvc03.ViewModels.Trainer;

namespace mvc03.Services
{
    public class TrainerService :ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        public TrainerService (ITrainerRepository trainerRepository, IMapper mapper, ISessionRepository sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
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

        public async Task<bool> CreateTrainer(CreateTrainerViewModel model)
        {
            var isOldEnough = model.DOB<= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;

            if (await _trainerRepository.Any(m => model.Email == m.Email))
                return false;

            if (await _trainerRepository.Any(m => model.Phone == m.Phone))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            var result =await _trainerRepository.Add(trainer);
            return result>0;
        }

        public async Task<bool> Remove(int id)
        {
            var trainer = await _trainerRepository.GetById(id);
            if (trainer is null)
                return false;
            if (await _sessionRepository.Any(s => s.TrainerId == id &&
                      s.StartDate >= DateOnly.FromDateTime(DateTime.Today)))
                return false;


            var result =  await _trainerRepository.Remove(trainer);
            return result > 0;
            
        }
    }
}
