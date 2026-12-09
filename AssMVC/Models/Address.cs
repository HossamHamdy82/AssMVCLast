namespace GymManagementSystem.Models
{
    /// <summary>
    /// Value object embedded into GymUser (complex property).
    /// Not a separate entity table.
    /// </summary>
    public class Address
    {
        public int BuildingNumber { get; set; }
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
    }
}
