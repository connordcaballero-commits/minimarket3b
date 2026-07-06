using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using minimarket3b.Data;
using minimarket3b.Models;

namespace minimarket3b.Controllers
{
    public class CajeroController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CajeroController(ApplicationDbContext context)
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
            var hoy = DateTime.Today;

            var ventasHoy = _context.Ventas
                .Where(v => v.Fecha.Date == hoy)
                .ToList();

            var idsVentasHoy = ventasHoy.Select(v => v.IdVenta).ToList();

            var productosVendidos = _context.DetalleVenta
                .Where(d => d.IdVenta.HasValue && idsVentasHoy.Contains(d.IdVenta.Value))
                .Sum(d => (int?)d.Cantidad) ?? 0;

            var vm = new CajeroInicioViewModel
            {
                VendidoHoy = ventasHoy.Sum(v => v.Total),
                VentasRealizadas = ventasHoy.Count,
                ProductosVendidos = productosVendidos,
                VentasEfectivo = ventasHoy.Count(v => v.MetodoPago == "Efectivo"),
                VentasTarjeta = ventasHoy.Count(v => v.MetodoPago == "Tarjeta"),
                UltimasVentas = ventasHoy
                    .OrderByDescending(v => v.Fecha)
                    .Take(4)
                    .Select(v => new VentaResumen
                    {
                        IdVenta = v.IdVenta,
                        Fecha = v.Fecha,
                        Total = v.Total
                    })
                    .ToList(),
                StockBajo = _context.Productos
                    .Where(p => p.Estado == true && p.Stock < 10)
                    .OrderBy(p => p.Stock)
                    .Take(4)
                    .Select(p => new ProductoStockBajo
                    {
                        Nombre = p.Nombre,
                        Stock = p.Stock
                    })
                    .ToList()
            };

            return View(vm);
        }
    }
}