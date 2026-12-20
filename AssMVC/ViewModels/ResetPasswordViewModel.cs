using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "Please Enter the new Password")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Please Confirm the Password")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords don‘t match")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
