namespace Bus_Management_System.Models
{
    public class PendingBooking
    {
        public int Id { get; set; }
      

        public string Status { get; set; }

        public DateTime BookingDate { get; set; }

        public int totalAmount { get; set; }

        public int TotalSeat { get; set; }

        public string? passengerPhone { get; set; }

        public string? passengerEmail { get; set; }

        public string? passengerFullName { get; set; }

        public string? passengerBoardingPoint { get; set; }

       

        public DateTime CreatedAt {  get; set; }

        public DateTime ExpiredAt { get; set; }

        // Foreign Keys
        public int UserId { get; set; }

        public string TransactionId { get; set; }
        public int TripId { get; set; }

    }
}
