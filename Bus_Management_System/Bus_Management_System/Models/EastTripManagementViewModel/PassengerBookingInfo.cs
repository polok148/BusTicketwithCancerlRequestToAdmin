namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class PassengerBookingInfo
    {
        public int BookingId { get; set; }
        public string TransectionId { get; set; }
        public string Status { get; set; }
        public string BookingDate { get; set; }
        public decimal TotalAmount { get; set; }

        public string PassengerName { get; set; }
        public string PassengerPhone { get; set; }

        public string PassengerEmail {  get; set; }
       
        public string BoardingPoint { get; set; }

        public string BusName { get; set; }
        public string BusNumber { get; set; }

        public string BusType { get; set; }

        public string SourceCity { get; set; }
        public string DestinationCity { get; set; }

        public string TravelDate { get; set; }
        public string DepartureTime { get; set; }

        public string ArrivalTime { get; set; }

        public List<string> SeatNames { get; set; }

        public string BookedBy { get; set; }

        public string ReportingBy { get; set; }
    }
}
