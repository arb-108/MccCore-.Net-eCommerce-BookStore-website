using System.ComponentModel.DataAnnotations;

namespace mvcCore.ViewModels
{
    public class registerViewModel
    {
        [Required(ErrorMessage ="Full Name is Required")]
        public string FullName { get; set; }

        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage ="Password is Required")]
        [StringLength(40,MinimumLength =3,ErrorMessage ="The {0} must be at {2} and at {1} character long.")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword",ErrorMessage ="Confirm Password must match.")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
