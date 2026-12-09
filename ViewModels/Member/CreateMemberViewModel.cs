using mvc03.Entities;
using mvc03.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace mvc03.ViewModels.Member
{
    public class CreateMemberViewModel
    {
        [Required]
        public string Name { get; set; } = null!;
        public string BuildingNumber { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public DateOnly JoinDate { get; set; }
        public string Photo { get; set; } = null!;
    }
}
