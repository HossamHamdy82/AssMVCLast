namespace GymManagementSystem.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        // Navigation: Member 1 --- * Membership
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
