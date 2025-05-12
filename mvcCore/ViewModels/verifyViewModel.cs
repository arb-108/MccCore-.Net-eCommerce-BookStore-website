using System.ComponentModel.DataAnnotations;

namespace mvcCore.ViewModels
{
    public class verifyViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
