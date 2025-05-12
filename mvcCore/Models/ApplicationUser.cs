using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace mvcCore.Models
{
    public class ApplicationUser:IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }
        public ICollection<Invoice> Invoices { get; set; }
        public ICollection<Return> Returns { get; set; }
    }
}
