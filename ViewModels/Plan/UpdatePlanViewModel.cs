using System.ComponentModel.DataAnnotations;

namespace mvc03.ViewModels.Plan
{
    public class UpdatePlanViewModel
    {
        public int Id { get; set; }
        [Display(Name= "Plan")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.1,10000, ErrorMessage ="Price must be between 0.1 and 10000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "DurationDays is required")]
        [Range(1, 365, ErrorMessage = "DurationDays must be between 1 and 365")]
        [Display(Name = "Duration In Days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage ="Description is required" )]
        [StringLength(200,MinimumLength = 5, ErrorMessage ="Description must be between 5 and 200")]
        public string Description { get; set; } = null!;
    }
}
