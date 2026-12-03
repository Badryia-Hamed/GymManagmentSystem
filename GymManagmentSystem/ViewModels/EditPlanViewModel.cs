using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels
{
    public class EditPlanViewModel
    {
        public int PlanId { get; set; }
        public string Name { get; set; }
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 10000, ErrorMessage = "Price must be a positive number.")]
        [Display(Name = "Price (EGP)")]
        public  decimal Price { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 200 characters.")]
        public string Description { get; set; }
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

    }
}
