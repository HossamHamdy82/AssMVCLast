using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models
{
    public class CreateMemberShipViewModel
    {
        [Display(Name = "Member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid member.")]
        public int MemberId { get; set; }
        [Display(Name = "Plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plan.")]
        public int PlanId { get; set; }
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
    }
}
