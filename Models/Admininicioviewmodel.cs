namespace minimarket3b.Models
{
    public class AdminInicioViewModel
    {
        public decimal VentasHoy { get; set; }

        public decimal VentasMes { get; set; }

        public int ProductosActivos { get; set; }

        public int StockBajoCantidad { get; set; }

        public List<VentaDiaCorto> Ventas7Dias { get; set; } = new();

        public List<CategoriaVentas> VentasPorCategoria { get; set; } = new();

        public List<ProductoTop> Top5Productos { get; set; } = new();

        public List<ProductoStockBajo> StockBajo { get; set; } = new();
    }

    public class VentaDiaCorto
    {
        public string Etiqueta { get; set; } = "";

        public decimal Total { get; set; }
    }

    public class CategoriaVentas
    {
        public string Nombre { get; set; } = "";

        public decimal Total { get; set; }
    }

    public class ProductoTop
    {
        public string Nombre { get; set; } = "";

        public int Cantidad { get; set; }
    }
}