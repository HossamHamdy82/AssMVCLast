using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models
{
    public class UpdateMemberViewModel
    {
        public string Name { get; set; } = default!;

        [Required (ErrorMessage ="Email is required"), EmailAddress]
        [StringLength(250, ErrorMessage = "Email cannot exceed 250 characters")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;
        [Required (ErrorMessage ="Phone is required"), Phone]
        [StringLength(11, ErrorMessage = "Phone must be Egyptain number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Egyptian phone number")]
        public string Phone { get; set; } = default!;
        [Required (ErrorMessage ="Building number is required")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }
        [Required (ErrorMessage ="Street is required")]
        [StringLength(100, ErrorMessage = "Street cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces")]
        public string Street { get; set; } = default!;
        [Required (ErrorMessage ="City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; } = default!;
    }
}
