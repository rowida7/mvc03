using Microsoft.AspNetCore.Mvc;
using mvc03.Entities;

namespace mvc03.Repositories.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAll(CancellationToken ct);
        Task<Plan?> GetById(int id, CancellationToken ct);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
