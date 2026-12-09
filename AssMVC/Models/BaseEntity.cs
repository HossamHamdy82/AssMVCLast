namespace GymManagementSystem.Models
{
    /// <summary>Base class inherited by every stored entity.</summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
