namespace Bus_Management_System.Models.TicketsBookingViewModel
{
    public class RefundViewModel
    {

        public string issuedByUser { get; set; }
       public string Email { get; set; }

        public string Phone { get; set; }

       public int OriginalAmount { get; set; }

        public int RefundAmount { get; set; }

        public string TransactionId { get; set; }

        public string? RefundStatus { get; set; }

        public string? paymentMethod { get; set; }


        
    }
}
