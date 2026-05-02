namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class TripSearchResultViewModel
    {
        public int TripId { get; set; }
        public DateOnly TravelDate { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public decimal FareAmount { get; set; }
        public int AvailableSeat { get; set; }
        public TimeSpan Duration { get; set; }
        // Bus Info
        public int BusId { get; set; }
        public string BusNumber { get; set; }
        public string BusType { get; set; }

        public string BusName { get; set; }



        // Route Info
        public int RouteId { get; set; }
        public string SourceCity { get; set; }
        public string DestinationCity { get; set; }


        public List<City> Cities { get; set; }   
    }
}
