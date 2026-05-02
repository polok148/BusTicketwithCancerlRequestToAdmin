using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TicketsBookingViewModel
{
    public class PaymentViewModel
    {

        public string issuedByUser { get; set; }
       public string Email { get; set; }
       
        public string Phone { get; set; }

        public string Status { get; set; }
      
        public int TotalAmount { get; set; }

        public string TransactionId { get; set; }

        public string? RefundStatus { get; set; }

        public string? paymentMethod { get; set; }


        public DateTime? RefundDate { get; set; }

        

    }
}
