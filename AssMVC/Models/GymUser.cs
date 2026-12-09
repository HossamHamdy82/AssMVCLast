using GymManagementSystem.Enums;

namespace GymManagementSystem.Models
{
    /// <summary>Shared person profile. Inherited by Member and Trainer.</summary>
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }

        // Complex property (stored in the owner's table, no separate table)
        public Address Address { get; set; } = new();
    }
}
