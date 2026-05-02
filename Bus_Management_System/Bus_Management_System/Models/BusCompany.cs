using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class BusCompany
    {
        [Key]
        public int BusCompanyId { get; set; }
        public string CompanyName { get; set; }

        //navigation prperties
        public List<Bus> Buse { get; set; }
    }
}
