namespace MVC_project.Models
{
    public class MembershipViewModel
    {
        public int MemberShipId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = default!;
        public int Timeleft => Math.Max(0, (int)(EndDate - DateTime.Now).TotalDays);

    }
}
