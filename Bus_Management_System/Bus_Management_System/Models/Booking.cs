using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        public string Status { get; set; }

        public DateTime BookingDate { get; set; }

        public int TotalAmount {  get; set; }

        public string? passengerPhone { get; set; }

        public string? passengerEmail { get; set; }

        public string? passengerFullName { get; set; }

        public string? passengerBoardingPoint { get; set; }

        public DateTime CancellationDeadline { get; set; }


        public string TransactionId { get; set; }
        // Foreign Keys
        public int UserId { get; set; }
        public int TripId { get; set; }

        

        //Navigation properties

        public User User { get; set; }

        public Trip Trip { get; set; }

        public Payment Payment { get; set; }
        public Cancellation Cancellation { get; set; }
       public List<BookingSeat> BookingSeat { get; set; }
     

        
       
    }
}
