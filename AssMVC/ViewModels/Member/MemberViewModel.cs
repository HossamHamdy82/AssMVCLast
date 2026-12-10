using System.ComponentModel.DataAnnotations;

namespace AssMVC.ViewModels.Member
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Member Name")]
        public string Name { get; set; } = default!;
        [Display(Name = "Email Address")]
        [EmailAddress]
        public string EmailAddress { get; set; } = default!;
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = default!;
        [Display(Name = "Gender")]
        public string Gender { get; set; } = default!;
    }
}
