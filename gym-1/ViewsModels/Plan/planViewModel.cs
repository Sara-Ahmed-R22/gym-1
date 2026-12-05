namespace gym_1.ViewsModels.Plan
{
    public class planViewModel
    {
        public int Id { get; set; }
        public string name { get; set; } 
        public string description { get; set; }
        public decimal price { get; set; }
        public int durationDays { get; set; }
        public bool isActive { get; set; }
    }
}
