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
            DashboardViewModel dashboard = new DashboardViewModel();

            dashboard.TotalVentas = _context.Ventas.Sum(v => (decimal?)v.Total) ?? 0;

            dashboard.TotalTransacciones = _context.Ventas.Count();

            dashboard.TicketPromedio = _context.Ventas.Any()
                ? _context.Ventas.Average(v => v.Total)
                : 0;
            dashboard.VentasDiarias = _context.Ventas
                .AsEnumerable()
                .GroupBy(v => v.Fecha.Date)
                .Select(g => new VentasDiarias
                {
                    Fecha = g.Key.ToString("dd/MM"),
                    Total = g.Sum(x => x.Total)
                })
                .OrderBy(x => DateTime.ParseExact(x.Fecha, "dd/MM", null))
                .ToList();
            return View(dashboard);
        }
    }
}