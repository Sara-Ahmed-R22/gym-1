namespace gym_1.ViewsModels.Member
{
    public class MemberDetailsViewModel : memberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        public string? PlanName { get; set; }
      
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }


    }
}
