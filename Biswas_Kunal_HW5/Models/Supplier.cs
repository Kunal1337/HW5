using System;
using System.ComponentModel.DataAnnotations;

namespace Biswas_Kunal_HW5.Models
{
   
    public class Supplier
    {
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "The Supplier name is required.")]
        [Display(Name = "Supplier Name")]
        public string SupplierName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}