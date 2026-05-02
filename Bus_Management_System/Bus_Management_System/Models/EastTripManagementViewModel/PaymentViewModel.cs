namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class PaymentViewModel
    {
        public string StoreId { get; set; }
        public string StorePassword { get; set; }
        public bool IsSandbox { get; set; } = true;
    }
}
