namespace GymManagementSystem.Models
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // FK + navigation: Trainer 1 --- * Session
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;
    }
}
