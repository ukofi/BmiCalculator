using System.ComponentModel.DataAnnotations;

namespace BmiCalculator.Models
{
    public class BmiInputModel
    {
        [Required(ErrorMessage = "Please enter your weight.")]
        [Range(1, 500, ErrorMessage = "Please enter a valid weight between 1 and 500 kg.")]
        [Display(Name = "Your Weight (kg)")]
        public double? Weight { get; set; }

        [Required(ErrorMessage = "Please enter your height.")]
        [Range(50, 300, ErrorMessage = "Please enter a valid height between 50 and 300 cm.")]
        [Display(Name = "Your Height (cm)")]
        public double? Height { get; set; }
    }
}
