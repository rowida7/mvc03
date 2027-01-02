using mvc03.Entities;
using mvc03.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace mvc03.ViewModels.Member
{
    public class CreateMemberViewModel
    {
        public IFormFile Photo { get; set; } = default!;

        [Required(ErrorMessage = "Name Is Required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage ="Name must be letters and spaces only")]
        [StringLength(50, MinimumLength =2, ErrorMessage ="Name must be at least 2 chars")]
        public string Name { get; set; } = null!;


        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1,9000, ErrorMessage ="number must be between 1-9000")]
        [Display(Name ="Building No.")]
        public int BuildingNumber { get; set; } 


        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(100, MinimumLength =2, ErrorMessage = "Street must be at least 2 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street must be letters and spaces only")]

        public string Street { get; set; } = null!;


        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be at least 2 chars")]
        [Required(ErrorMessage = "City Is Required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City must be letters and spaces only")]

        public string City { get; set; } = null!;



        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage ="Wrong Email Format")]
        [StringLength(100,ErrorMessage ="Email at max is 100 chars")]
        public string Email { get; set; } = null!;


        [Required(ErrorMessage = "Phone Number Is Required")]
        [RegularExpression(@"^(010||011||012||015)\d{8}$",ErrorMessage="Phone number should be a valid 11 numbers")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = null!;


        [Required(ErrorMessage = "Date Is Required")]
        [DataType(DataType.Date)]
        [Display(Name="Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender Is Required")]

        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Date Is Required")]

        [DataType(DataType.Date)]
        public DateOnly JoinDate { get; set; }

    }
}
