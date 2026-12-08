using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using mvc03.Entities;
using mvc03.Repositories;
using mvc03.Repositories.Contract;
using mvc03.Services.Contract;
using mvc03.ViewModels.Plan;
namespace mvc03.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository,IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        

        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAll(ct);

            //var plansVM = plans.Select(p => new PlanViewModel()
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Price = p.Price,
            //    IsActive = p.IsActive,
            //    Description = p.Description,
            //    DurationDays = p.DurationDays
            //});

            var plansVM = _mapper.Map<IEnumerable<PlanViewModel>>(plans);
            return plansVM;
        }


        public async Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken ct)
        {

            var plan = await _planRepository.GetById(id, ct);

            if (plan is null || !plan.IsActive)
                return null;


            if (await HasCurrentMembership(id))
                return null;

            //var planToUpdate = new UpdatePlanViewModel()
            //{
            //    Name = plan.Name,
            //    Price = plan.Price,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays
            //};

            var planToUpdate = _mapper.Map<UpdatePlanViewModel>(plan);
            return planToUpdate;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {

            var plan = await _planRepository.GetById(id, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMembership(id))
                return false;


            //plan.Name = updatedPlan.Name;
            //plan.Price = updatedPlan.Price;
            //plan.Description = updatedPlan.Description;
            //plan.DurationDays = updatedPlan.DurationDays;
           

            _mapper.Map<Plan>(updatedPlan);
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;

            return result;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetById(id, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembership(id)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) >0;

        }
        //Helper Method
        private async Task<bool> HasCurrentMembership(int id)
        {
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);

            return hasActiveMemberships;
        }



    }
}
