namespace MVC_project.Models.trainerViewModels
{
    public class DetailsViewModel : IndexViewModel
    {
        public string Gender { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string HireDate { get; set; } = default!;
    }
}
