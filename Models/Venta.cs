using System.ComponentModel.DataAnnotations;

namespace minimarket3b.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        public DateTime Fecha { get; set; }

        public int? IdCliente { get; set; }

        public int? IdUsuario { get; set; }

        public string? TipoComprobante { get; set; }

        public string? NumeroComprobante { get; set; }

        public string? MetodoPago { get; set; }

        public decimal Total { get; set; }
    }
}