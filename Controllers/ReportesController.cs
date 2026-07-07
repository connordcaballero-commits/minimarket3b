using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using minimarket3b.Data;
using minimarket3b.Models;
using System.Linq;

namespace minimarket3b.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var hoy = DateTime.Today;

            var ventasHoy = _context.Ventas
                .Where(v => v.Fecha.Date == hoy)
                .OrderBy(v => v.Fecha)
                .ToList();

            var idsVentasHoy = ventasHoy.Select(v => v.IdVenta).ToList();

            var detalles = _context.DetalleVenta
                .Where(d => d.IdVenta.HasValue && idsVentasHoy.Contains(d.IdVenta.Value))
                .ToList();

            var idsProductos = detalles
                .Where(d => d.IdProducto.HasValue)
                .Select(d => d.IdProducto!.Value)
                .Distinct()
                .ToList();

            var nombresProductos = _context.Productos
                .Where(p => idsProductos.Contains(p.IdProducto))
                .ToDictionary(p => p.IdProducto, p => p.Nombre ?? "");

            var vm = new ReporteDiarioViewModel { Fecha = hoy };

            foreach (var venta in ventasHoy)
            {
                var items = detalles
                    .Where(d => d.IdVenta == venta.IdVenta)
                    .Select(d => new ItemReporte
                    {
                        NombreProducto = d.IdProducto.HasValue && nombresProductos.ContainsKey(d.IdProducto.Value)
                            ? nombresProductos[d.IdProducto.Value]
                            : "(Producto eliminado)",
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        SubTotal = d.SubTotal
                    })
                    .ToList();

                vm.Ventas.Add(new VentaReporte
                {
                    IdVenta = venta.IdVenta,
                    Fecha = venta.Fecha,
                    MetodoPago = venta.MetodoPago,
                    Total = venta.Total,
                    Items = items
                });
            }

            return View(vm);
        }
    }
}