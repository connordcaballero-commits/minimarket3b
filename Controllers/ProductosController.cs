using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using minimarket3b.Data;
using minimarket3b.Models;

namespace minimarket3b.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var productos = _context.Productos
                                    .Include(p => p.Categoria)
                                    .ToList();

            ViewBag.Categorias = _context.Categorias.ToList();

            return View(productos);
        }
        /*parte de editar*/
        public IActionResult Edit(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }
        [HttpPost]
        public IActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                var productoExistente = _context.Productos.Find(producto.IdProducto);

                if (productoExistente == null)
                {
                    return NotFound();
                }

                productoExistente.Nombre = producto.Nombre;
                productoExistente.Codigo = producto.Codigo;
                productoExistente.Precio = producto.Precio;
                productoExistente.Stock = producto.Stock;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(producto);
        }
        /*parte de eliminar*/
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto != null)
            {
                _context.Productos.Remove(producto);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Create(Producto producto)
        {
            producto.Estado = true;

            _context.Productos.Add(producto);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}