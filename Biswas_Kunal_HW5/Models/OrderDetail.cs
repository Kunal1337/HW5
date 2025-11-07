using System.ComponentModel.DataAnnotations;

namespace Biswas_Kunal_HW5.Models
{
    public class OrderDetail
    {




        [Display(Name = "Quantity:")]
        public Int32 Quantity { get; set; }


        [Required(ErrorMessage = "The price is required.")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

    }
}
