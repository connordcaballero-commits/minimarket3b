using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using minimarket3b.Data;
using minimarket3b.Models;
using System.Globalization;

namespace minimarket3b.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "Administrador")
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }
            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            var hoy = DateTime.Today;
            var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
            var hace7Dias = hoy.AddDays(-6);
            var cultura = new CultureInfo("es-PE");

            var ventasHoy = _context.Ventas
                .Where(v => v.Fecha.Date == hoy)
                .ToList();

            var ventasMes = _context.Ventas
                .Where(v => v.Fecha.Date >= inicioMes && v.Fecha.Date <= hoy)
                .ToList();

            var ventasUltimos7 = _context.Ventas
                .Where(v => v.Fecha.Date >= hace7Dias && v.Fecha.Date <= hoy)
                .ToList();

            var vm = new AdminInicioViewModel
            {
                VentasHoy = ventasHoy.Sum(v => v.Total),
                VentasMes = ventasMes.Sum(v => v.Total),
                ProductosActivos = _context.Productos.Count(p => p.Estado == true)
            };

            for (int i = 6; i >= 0; i--)
            {
                var dia = hoy.AddDays(-i);
                var totalDia = ventasUltimos7.Where(v => v.Fecha.Date == dia).Sum(v => v.Total);

                vm.Ventas7Dias.Add(new VentaDiaCorto
                {
                    Etiqueta = cultura.TextInfo.ToTitleCase(dia.ToString("ddd dd", cultura)),
                    Total = totalDia
                });
            }

            var productosStockBajo = _context.Productos
                .Where(p => p.Estado == true && p.Stock < 10)
                .OrderBy(p => p.Stock)
                .ToList();

            vm.StockBajoCantidad = productosStockBajo.Count;
            vm.StockBajo = productosStockBajo
                .Take(4)
                .Select(p => new ProductoStockBajo { Nombre = p.Nombre ?? "", Stock = p.Stock })
                .ToList();

            var productos = _context.Productos
                .Include(p => p.Categoria)
                .ToList()
                .ToDictionary(p => p.IdProducto, p => p);

            var detalles = _context.DetalleVenta.ToList();

            var categoriaTotales = new Dictionary<string, decimal>();
            var productoCantidades = new Dictionary<int, int>();

            foreach (var detalle in detalles)
            {
                if (!detalle.IdProducto.HasValue || !productos.ContainsKey(detalle.IdProducto.Value))
                {
                    continue;
                }

                var producto = productos[detalle.IdProducto.Value];
                var nombreCategoria = producto.Categoria?.Nombre ?? "Sin categoría";

                categoriaTotales[nombreCategoria] = categoriaTotales.GetValueOrDefault(nombreCategoria) + detalle.SubTotal;
                productoCantidades[detalle.IdProducto.Value] = productoCantidades.GetValueOrDefault(detalle.IdProducto.Value) + detalle.Cantidad;
            }

            vm.VentasPorCategoria = categoriaTotales
                .OrderByDescending(kv => kv.Value)
                .Select(kv => new CategoriaVentas { Nombre = kv.Key, Total = kv.Value })
                .ToList();

            vm.Top5Productos = productoCantidades
                .OrderByDescending(kv => kv.Value)
                .Take(5)
                .Select(kv => new ProductoTop { Nombre = productos[kv.Key].Nombre ?? "", Cantidad = kv.Value })
                .ToList();

            return View(vm);
        }
    }
}