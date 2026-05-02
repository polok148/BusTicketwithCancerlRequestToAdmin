using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Payment
    {
        [Key]
        public string TransactionId { get; set; }
       public string PaymentMethod { get; set; }

        public string BankTranId { get; set; }
        
        public bool IsTicketSent { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt {  get; set; }

        public string? RefundStatus { get; set; }

        public DateTime? RefundDate { get; set; }
        // Foreign Key
        public int BookingId { get; set; }

        //Navigation property
        public Booking Booking { get; set; }
    }
}
