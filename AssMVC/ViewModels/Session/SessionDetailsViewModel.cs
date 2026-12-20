using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_project.Models.Session
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int Capacity { get; set; }
        [NotMapped]
        public string Status => StartTime > DateTime.Now ? "Upcoming" : EndTime > DateTime.Now ? "Ongoing" : "Completed";
    }
}
