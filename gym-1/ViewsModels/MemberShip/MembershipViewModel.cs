namespace gym_1.ViewsModels.MemberShip
{
    public class MembershipViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string PlanName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public int remainingDays => (int)((Math.Ceiling((EndDate - DateTime.Now).TotalDays))); 
    }
}
