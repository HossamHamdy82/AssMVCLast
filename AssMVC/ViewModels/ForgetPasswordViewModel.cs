using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Please Enter your Email")]
        [EmailAddress]
        public string Email { get; set; } = default!;
    }
}
