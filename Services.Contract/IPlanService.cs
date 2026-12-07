using Microsoft.AspNetCore.Mvc;
using mvc03.ViewModels.Plan;

namespace mvc03.Services.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct);
        Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct);
        Task<bool> ToggleActivationAsync (int id,CancellationToken ct);

    }
}
