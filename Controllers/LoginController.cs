using Microsoft.AspNetCore.Mvc;
using minimarket3b.Data;
using System.Linq;

namespace minimarket3b.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string usuario, string contrasena)
        {
            var user = _context.Usuarios
                .FirstOrDefault(u => u.Usuario == usuario
                                  && u.Contrasena == contrasena);

            if (user != null)
            {
                HttpContext.Session.SetString("Rol", user.Rol);
                HttpContext.Session.SetString("NombreUsuario", user.Nombre);
                if (user.Rol == "Administrador")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (user.Rol == "Cajero")
                {
                    return RedirectToAction("Index", "Cajero");
                }
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }
    }
}