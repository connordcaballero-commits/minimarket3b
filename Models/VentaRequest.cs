namespace minimarket3b.Models
{
    public class VentaRequest
    {
        public decimal Total { get; set; }

        public string MetodoPago { get; set; } = "Efectivo";

        public List<ItemCarrito> Carrito { get; set; } = new();
    }

    public class ItemCarrito
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = "";

        public decimal Precio { get; set; }

        public int Cantidad { get; set; }
    }
}