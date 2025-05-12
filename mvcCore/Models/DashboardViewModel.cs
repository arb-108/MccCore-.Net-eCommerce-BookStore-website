namespace mvcCore.Models
{
    public class DashboardViewModel
    {
        public int CancelledOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public List<Book> Books { get; set; }

    }
}
