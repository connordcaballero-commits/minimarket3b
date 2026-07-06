using System.ComponentModel.DataAnnotations;

namespace minimarket3b.Models
{
    public class Inventario
    {
        [Key]
        public int IdInventario { get; set; }

        public int IdProducto { get; set; }

        public string? TipoMovimiento { get; set; }

        public int Cantidad { get; set; }

        public DateTime Fecha { get; set; }
    }
}