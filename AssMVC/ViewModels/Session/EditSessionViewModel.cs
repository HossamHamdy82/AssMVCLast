using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models.Session
{
    public class EditSessionViewModel
    {
        public int Id { get; set; }

        [StringLength(200,ErrorMessage ="Description Cannot be less than 4 letters"), MinLength(4)]
        public string Description { get; set; } = default!;
        public int TrainerId { get; set; }

        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "Start Date must be specified")]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "End Date must be specified")]
        public DateTime EndDate { get; set; }
    }
}
