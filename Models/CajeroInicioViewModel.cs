namespace minimarket3b.Models
{
    public class CajeroInicioViewModel
    {
        public decimal VendidoHoy { get; set; }
        public int VentasRealizadas { get; set; }
        public int ProductosVendidos { get; set; }
        public int VentasEfectivo { get; set; }
        public int VentasTarjeta { get; set; }
        public List<VentaResumen> UltimasVentas { get; set; } = new();
        public List<ProductoStockBajo> StockBajo { get; set; } = new();
    }

    public class VentaResumen
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
    }

    public class ProductoStockBajo
    {
        public string Nombre { get; set; } = "";
        public int Stock { get; set; }
    }
}