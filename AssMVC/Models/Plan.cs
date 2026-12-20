namespace GymManagementSystem.Models
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation: Plan 1 --- * Membership
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
