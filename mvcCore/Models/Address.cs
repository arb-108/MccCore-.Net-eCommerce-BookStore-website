using System.ComponentModel.DataAnnotations;

namespace mvcCore.Models
{
    public class Address
    {
        [Required(ErrorMessage = "Street is required.")]
        [StringLength(255)]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100)]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [StringLength(100)]
        public string State { get; set; }

        [Required(ErrorMessage = "Zip Code is required.")]
        [StringLength(20)]
        public string ZipCode { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(100)]
        public string Country { get; set; }
    }
}
