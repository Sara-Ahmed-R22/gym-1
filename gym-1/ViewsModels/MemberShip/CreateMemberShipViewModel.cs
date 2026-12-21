using System.ComponentModel.DataAnnotations;

namespace gym_1.ViewsModels.MemberShip
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Plan is required")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Member is required")]
        [Display(Name = "Member")]
        public int memberId { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
