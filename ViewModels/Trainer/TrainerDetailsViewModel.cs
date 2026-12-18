using mvc03.Entities;
using mvc03.Entities.Enums;

namespace mvc03.ViewModels.Trainer
{
    public class TrainerDetailsViewModel
    {
        public int Id {  get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly HireDate { get; set; }
        public DateOnly DOB { get; set; }
        public Speciality Speciality { get; set; }
        public Gender Gender { get; set; }
        public string Address { get; set; } = null!;
    }
}
