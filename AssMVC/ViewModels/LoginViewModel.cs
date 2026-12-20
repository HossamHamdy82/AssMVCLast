using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid EmailAddress")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string password { get; set; } = default!;

        [Display(Name ="Remember Me")]
        public bool RememberMe { get; set; }
    }
}
