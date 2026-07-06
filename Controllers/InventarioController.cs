using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using minimarket3b.Data;
using System.Linq;

namespace minimarket3b.Controllers
{
    public class InventarioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventarioController(ApplicationDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "Cajero")
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }
            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            var productos = _context.Productos
                        .Include(p => p.Categoria)
                        .ToList();

            return View(productos);
        }
    }
}