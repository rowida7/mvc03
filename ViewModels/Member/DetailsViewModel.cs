using mvc03.Entities;
using mvc03.Entities.Enums;

namespace mvc03.ViewModels.Member
{
    public class DetailsViewModel
    {
 
        public int Id {  get; set; }
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? PlanName { get; set; }
        public string? Status { get; set; } 

    }
}
