using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Models
{
    /// <summary>
    /// Junction entity between Member and Plan.
    /// Has its own Id because the same member can subscribe to the same plan more than once.
    /// </summary>
    public class Membership : BaseEntity
    {
        // Attributes on the relationship
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Foreign keys + navigations
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        // Computed (not stored)
        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;

        [NotMapped]
        public string Status => IsActive ? "Active" : "Expired";
    }
}
