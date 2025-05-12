using System.ComponentModel.DataAnnotations;

namespace mvcCore.ViewModels
{
    public class changePasswordViewModel
    {

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "The {0} must be at {2} and at {1} character long.")]
        [DataType(DataType.Password)]
        [Compare("NewConfirmPassword", ErrorMessage = "Confirm Password must match.")]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; }


        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        public string NewConfirmPassword { get; set; }
    }
}
