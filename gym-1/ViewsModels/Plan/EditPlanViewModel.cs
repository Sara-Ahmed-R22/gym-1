using System.ComponentModel.DataAnnotations;

namespace gym_1.ViewsModels.Plan
{
    public class EditPlanViewModel
    {
        public string name { get; set; }
        [Required(ErrorMessage = "Description is Required")]
        public string description { get; set; }
        [Display(Name = "Price[EGP]")]
        public decimal price { get; set; }
        [Range (1,365)]
        public int durationDays { get; set; }   
    }
}
