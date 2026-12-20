namespace MVC_project.Models
{
    public class AnalyticsViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int NumberOfTrainers { get; set; }
        public int ActivePlans { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotalSessions => UpcomingSessions + OngoingSessions + CompletedSessions;
        public int ActiveMembersPrecentage => TotalMembers != 0 ? ((ActiveMembers * 100) / TotalMembers) : 0;
    }
}
