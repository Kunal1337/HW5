using Biswas_Kunal_HW5.Models;
using System.ComponentModel.DataAnnotations;

namespace Biswas_Kunal_HW5.Models
{
    public class Order
    {
        private const Decimal SERVICE_FEE_RATE = 0.0825m;


        public Int32 OrderID { get; set; }

        [Display(Name = "Order Number:")]
        public Int32 OrderNumber { get; set; }

        [Display(Name = "Order Date:")]
        [DisplayFormat(OrderDate = "{0:MM/dd/yyyy}")]
        public DateTime OrderDate { get; set; }

        [Display(Name = "Order Notes:")]
        public String OrderNotes { get; set; }



    }
}




