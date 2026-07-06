using System.ComponentModel.DataAnnotations;

namespace minimarket3b.Models
{
    public class Categoria
    {
        [Key]
        public int IdCategoria { get; set; }

        public string? Nombre { get; set; }

        public string? Descripcion { get; set; }
    }
}