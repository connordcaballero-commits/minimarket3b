using System.ComponentModel.DataAnnotations;

namespace minimarket3b.Models.Clases
{
    public class Usuarios
    {
        [Key]
        public int IdUsuario { get; set; }

        public string Nombre { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }
    }
}