using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cosas.Data;
using Cosas.Models;

namespace Cosas.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var productos = _context.Productos
                .Include(p => p.Usuario)
                .Include(p => p.Categoria);

            return View(await productos.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["usuarioId"] = new SelectList(_context.Usuarios, "id", "nombre_completo");
            ViewData["categoriaId"] = new SelectList(_context.Categorias, "id", "nombre");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["usuarioId"] = new SelectList(_context.Usuarios, "id", "nombre_completo", producto.usuarioId);
            ViewData["categoriaId"] = new SelectList(_context.Categorias, "id", "nombre", producto.categoriaId);

            return View(producto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound();

            ViewData["usuarioId"] = new SelectList(_context.Usuarios, "id", "nombre_completo", producto.usuarioId);
            ViewData["categoriaId"] = new SelectList(_context.Categorias, "id", "nombre", producto.categoriaId);

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["usuarioId"] = new SelectList(_context.Usuarios, "id", "nombre_completo", producto.usuarioId);
            ViewData["categoriaId"] = new SelectList(_context.Categorias, "id", "nombre", producto.categoriaId);

            return View(producto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos
                .Include(p => p.Usuario)
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}