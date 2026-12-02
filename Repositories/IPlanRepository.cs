using Microsoft.AspNetCore.Mvc;
using mvc03.Entities;

namespace mvc03.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAll(CancellationToken ct);
    }
}
