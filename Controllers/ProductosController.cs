using ApiProductosMysql.Data;
using ApiProductosMysql.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductosMysql.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult ObtenerProductos()
        {
            List<Producto> productos = _context.Productos.ToList();

            return Ok(productos);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerProductoPorId(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
            {
                return NotFound("Producto no encontrado");
            }

            return Ok(producto);
        }

        [HttpPost]
        public IActionResult CrearProducto(Producto producto)
        {
            if (producto.Nombre == "")
            {
                return BadRequest("El nombre es obligatorio");
            }

            if (producto.Precio <= 0)
            {
                return BadRequest("El precio debe ser mayor a 0");
            }

            if (producto.Stock < 0)
            {
                return BadRequest("El stock no puede ser negativo");
            }

            _context.Productos.Add(producto);
            _context.SaveChanges();

            return Ok("Producto creado correctamente");
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarProducto(int id, Producto productoActualizado)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
            {
                return NotFound("Producto no encontrado");
            }

            producto.Nombre = productoActualizado.Nombre;
            producto.Descripcion = productoActualizado.Descripcion;
            producto.Precio = productoActualizado.Precio;
            producto.Stock = productoActualizado.Stock;

            _context.SaveChanges();

            return Ok("Producto actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarProducto(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
            {
                return NotFound("Producto no encontrado");
            }

            _context.Productos.Remove(producto);
            _context.SaveChanges();

            return Ok("Producto eliminado correctamente");
        }
    }
}