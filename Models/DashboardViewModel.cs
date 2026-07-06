namespace minimarket3b.Models
{
    public class DashboardViewModel
    {
        public decimal TotalVentas { get; set; }

        public int TotalTransacciones { get; set; }

        public decimal TicketPromedio { get; set; }
        public List<VentasDiarias> VentasDiarias { get; set; }
            = new List<VentasDiarias>();
    }
}