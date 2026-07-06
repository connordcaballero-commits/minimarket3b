using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace minimarket3b.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        public string? Nombre { get; set; }
        public string? Codigo { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Estado { get; set; }
        public int? IdCategoria { get; set; }
        [ForeignKey("IdCategoria")]
        public Categoria? Categoria { get; set; }
    }
}
