using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using minimarket3b.Data;
using minimarket3b.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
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
            var vm = ObtenerReporteDelDia(DateTime.Today);
            return View(vm);
        }

        [HttpPost]
        public IActionResult CerrarDia()
        {
            var hoy = DateTime.Today;
            var reporte = ObtenerReporteDelDia(hoy);

            if (!reporte.Ventas.Any())
            {
                return Json(new { success = false, mensaje = "No hay ventas registradas hoy para cerrar." });
            }

            var pdfBytes = GenerarReportePdf(reporte);
            var pdfBase64 = Convert.ToBase64String(pdfBytes);

            var idsVentasHoy = reporte.Ventas.Select(v => v.IdVenta).ToList();

            var detalles = _context.DetalleVenta
                .Where(d => d.IdVenta.HasValue && idsVentasHoy.Contains(d.IdVenta.Value));
            _context.DetalleVenta.RemoveRange(detalles);

            var ventas = _context.Ventas
                .Where(v => idsVentasHoy.Contains(v.IdVenta));
            _context.Ventas.RemoveRange(ventas);

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                pdfBase64,
                nombreArchivo = $"ReporteVentas_{hoy:yyyyMMdd}.pdf"
            });
        }

        private ReporteDiarioViewModel ObtenerReporteDelDia(DateTime fecha)
        {
            var ventasDelDia = _context.Ventas
                .Where(v => v.Fecha.Date == fecha)
                .OrderBy(v => v.Fecha)
                .ToList();

            var idsVentas = ventasDelDia.Select(v => v.IdVenta).ToList();

            var detalles = _context.DetalleVenta
                .Where(d => d.IdVenta.HasValue && idsVentas.Contains(d.IdVenta.Value))
                .ToList();

            var idsProductos = detalles
                .Where(d => d.IdProducto.HasValue)
                .Select(d => d.IdProducto!.Value)
                .Distinct()
                .ToList();

            var nombresProductos = _context.Productos
                .Where(p => idsProductos.Contains(p.IdProducto))
                .ToDictionary(p => p.IdProducto, p => p.Nombre ?? "");

            var vm = new ReporteDiarioViewModel { Fecha = fecha };

            foreach (var venta in ventasDelDia)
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

            return vm;
        }

        private byte[] GenerarReportePdf(ReporteDiarioViewModel reporte)
        {
            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Minimarket3B").FontSize(16).Bold();
                        col.Item().Text("Reporte de ventas del día").FontSize(12).FontColor(Colors.Grey.Darken1);
                        col.Item().Text(reporte.Fecha.ToString("dd/MM/yyyy")).FontSize(10).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingTop(10).Column(col =>
                    {
                        foreach (var venta in reporte.Ventas)
                        {
                            col.Item().PaddingBottom(10).Column(ventaCol =>
                            {
                                ventaCol.Item().Row(row =>
                                {
                                    row.RelativeItem().Text($"Venta #{venta.IdVenta}").Bold();
                                    row.RelativeItem().AlignCenter().Text(venta.Fecha.ToString("hh:mm tt"));
                                    row.RelativeItem().AlignCenter().Text(venta.MetodoPago);
                                    row.RelativeItem().AlignRight().Text($"S/ {venta.Total:F2}").Bold();
                                });

                                foreach (var item in venta.Items)
                                {
                                    ventaCol.Item().PaddingLeft(10).Row(row =>
                                    {
                                        row.RelativeItem(3).Text($"{item.NombreProducto} x{item.Cantidad}").FontColor(Colors.Grey.Darken1);
                                        row.RelativeItem(1).AlignRight().Text($"S/ {item.SubTotal:F2}").FontColor(Colors.Grey.Darken1);
                                    });
                                }

                                ventaCol.Item().PaddingTop(4).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);
                            });
                        }

                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Text($"Total del día ({reporte.CantidadVentas} ventas)").FontSize(13).Bold();
                            row.RelativeItem().AlignRight().Text($"S/ {reporte.TotalDia:F2}").FontSize(13).Bold();
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Generado el ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.Span(DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")).FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            });

            return documento.GeneratePdf();
        }
    }
}