using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAPI.Data;
using TiendaAPI.Models;

namespace TiendaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly TiendaContext _context;
        public ProductosController(TiendaContext context) => _context = context;

        // GET: /api/productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetAll()
            => await _context.Productos.AsNoTracking().ToListAsync();

        //  GET: /api/productos/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var prod = await _context.Productos.FindAsync(id);
            return prod is null ? NotFound() : prod;
        }

        // POST: /api/productos
        [HttpPost]
        public async Task<ActionResult<Producto>> Create([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }

        // 🟡 PUT: /api/productos/5 → Editar producto existente
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Producto producto)
        {
            // Validar ID en URL vs cuerpo
            if (id != producto.Id)
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");

            // Validar modelo
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar existencia
            var existe = await _context.Productos.AnyAsync(p => p.Id == id);
            if (!existe)
                return NotFound();

            // Actualizar registro
            _context.Entry(producto).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent(); // 204: éxito sin contenido
        }

        // DELETE: /api/productos/5 → Eliminar producto
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var prod = await _context.Productos.FindAsync(id);
            if (prod is null)
                return NotFound();

            _context.Productos.Remove(prod);
            await _context.SaveChangesAsync();

            return NoContent(); // 204: eliminado correctamente
        }
    }
}
