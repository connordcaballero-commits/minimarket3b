using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using minimarket3b.Data;
using minimarket3b.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace minimarket3b.Controllers
{
    public class VentaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public VentaController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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
                .Where(p => p.Estado == true)
                .Include(p => p.Categoria)
                .ToList();

            ViewBag.Categorias = _context.Categorias.ToList();

            return View(productos);
        }

        [HttpPost]
        public IActionResult RegistrarVenta([FromBody] VentaRequest request)
        {
            var venta = new Venta
            {
                Fecha = DateTime.Now,
                MetodoPago = request.MetodoPago,
                Total = request.Total,
                TipoComprobante = "Boleta"
            };

            _context.Ventas.Add(venta);
            _context.SaveChanges();

            venta.NumeroComprobante = "B001-" + venta.IdVenta.ToString("D6");
            _context.SaveChanges();

            foreach (var item in request.Carrito)
            {
                var detalle = new DetalleVenta
                {
                    IdVenta = venta.IdVenta,
                    IdProducto = item.IdProducto,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.Precio,
                    SubTotal = item.Precio * item.Cantidad
                };

                _context.DetalleVenta.Add(detalle);

                var producto = _context.Productos
                    .FirstOrDefault(p => p.IdProducto == item.IdProducto);

                if (producto != null)
                {
                    producto.Stock -= item.Cantidad;
                }

                var movimiento = new Inventario
                {
                    IdProducto = item.IdProducto,
                    TipoMovimiento = "Salida",
                    Cantidad = item.Cantidad,
                    Fecha = DateTime.Now
                };

                _context.Inventario.Add(movimiento);
            }

            _context.SaveChanges();

            var nombreCajero = HttpContext.Session.GetString("Usuario") ?? "Cajero";
            var pdfBytes = GenerarBoletaPdf(venta, request.Carrito, nombreCajero);
            var pdfBase64 = Convert.ToBase64String(pdfBytes);

            return Json(new
            {
                success = true,
                pdfBase64 = pdfBase64,
                nombreArchivo = $"Boleta_{venta.NumeroComprobante}.pdf"
            });
        }

        private byte[] GenerarBoletaPdf(Venta venta, List<ItemCarrito> carrito, string nombreCajero)
        {
            var logoPath = Path.Combine(_env.WebRootPath, "Assets", "loder.png");
            byte[]? logoBytes = System.IO.File.Exists(logoPath) ? System.IO.File.ReadAllBytes(logoPath) : null;

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(300, 620, Unit.Point);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Content().Column(col =>
                    {
                        if (logoBytes != null)
                        {
                            col.Item().AlignCenter().Height(40).Image(logoBytes).FitArea();
                        }

                        col.Item().AlignCenter().PaddingTop(4).Text("Minimarket3B").FontSize(13).Bold();
                        col.Item().AlignCenter().Text("Av. Los Sauces 245, Lima").FontSize(8).FontColor(Colors.Grey.Darken1);

                        col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Boleta N°").FontColor(Colors.Grey.Darken1);
                            row.RelativeItem().AlignRight().Text(venta.NumeroComprobante);
                        });
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Fecha").FontColor(Colors.Grey.Darken1);
                            row.RelativeItem().AlignRight().Text(venta.Fecha.ToString("dd/MM/yyyy hh:mm tt"));
                        });
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Cajero").FontColor(Colors.Grey.Darken1);
                            row.RelativeItem().AlignRight().Text(nombreCajero);
                        });

                        col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        foreach (var item in carrito)
                        {
                            col.Item().PaddingVertical(2).Row(row =>
                            {
                                row.RelativeItem(3).Text($"{item.Nombre} x{item.Cantidad}");
                                row.RelativeItem(1).AlignRight().Text($"S/{(item.Precio * item.Cantidad):F2}");
                            });
                        }

                        col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Total").FontSize(14).Bold();
                            row.RelativeItem().AlignRight().Text($"S/{venta.Total:F2}").FontSize(14).Bold();
                        });

                        col.Item().PaddingTop(4).Row(row =>
                        {
                            row.RelativeItem().Text("Método de pago").FontColor(Colors.Grey.Darken1);
                            row.RelativeItem().AlignRight().Text(venta.MetodoPago);
                        });

                        col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        col.Item().AlignCenter().Text("¡Gracias por su compra!").FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            });

            return documento.GeneratePdf();
        }
    }
}