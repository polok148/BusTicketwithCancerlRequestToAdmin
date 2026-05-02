using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Bus
    {
        [Key]
        public int BusId { get; set; }

         public string BusNumber { get; set; }

         public string Type { get; set; }

        public string? Image {  get; set; }
        public int Capacity { get; set; }

         public int Status {  get; set; }

        //fk
        public int BusCompanyId { get; set; }


        //Navigation property
        public BusCompany Company { get; set; }
        public List<Trip> Trip { get; set; }

        public List<Seat> Seat {  get; set; }

    }
}
