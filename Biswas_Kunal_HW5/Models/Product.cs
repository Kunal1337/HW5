
using System;
using System.ComponentModel.DataAnnotations;

namespace Biswas_Kunal_HW5.Models
{
    public enum ProductType
    {
        NewHardback,
        NewPaperback,
        UsedHardback,
        UsedPaperback,
        Other
    }

    public class Product
    {
        public int ProductID { get; set; }

        [Required(ErrorMessage = "The product name is required.")]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "The price is required.")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

        // 5. Product Type: Uses the external enum.
        [Display(Name = "Type")]
        public ProductType Type { get; set; }
    }
}