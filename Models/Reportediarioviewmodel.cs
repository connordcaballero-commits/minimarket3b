namespace minimarket3b.Models
{
    public class ReporteDiarioViewModel
    {
        public DateTime Fecha { get; set; }

        public List<VentaReporte> Ventas { get; set; } = new();

        public decimal TotalDia => Ventas.Sum(v => v.Total);

        public int CantidadVentas => Ventas.Count;
    }

    public class VentaReporte
    {
        public int IdVenta { get; set; }

        public DateTime Fecha { get; set; }

        public string? MetodoPago { get; set; }

        public decimal Total { get; set; }

        public List<ItemReporte> Items { get; set; } = new();
    }

    public class ItemReporte
    {
        public string NombreProducto { get; set; } = "";

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal SubTotal { get; set; }
    }
}