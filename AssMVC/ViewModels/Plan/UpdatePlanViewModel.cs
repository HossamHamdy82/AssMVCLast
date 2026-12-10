using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan Name")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be longer")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price must be specified")]
        [Display(Name = "Price(EGP)")]
        [Range(0.01, 10000, ErrorMessage = "Enter a Valid price")]
        public decimal price { get; set; }

        [Required(ErrorMessage = "Please Specify the plan duration")]
        [Display(Name = "Duration(Days)")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365")]
        public int DurationDays { get; set; }
    }
}
