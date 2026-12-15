namespace MVC_project.Models.trainerViewModels
{
    public class IndexViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Specialities { get; set; } = default!;
        public string Address { get; set; } = default!;
    }
}
