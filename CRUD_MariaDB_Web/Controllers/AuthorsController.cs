using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD_MariaDB_Web.Context; 
using CRUD_MariaDB_Web.Models;

namespace CRUD_MariaDB_Web.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly PubsContext _context;

        public AuthorsController(PubsContext context)
        {
            _context = context;
        }

        // GET: Authors
        public async Task<IActionResult> Index()
        {
            // Obtenemos la lista de autores de MariaDB
            var authors = await _context.Authors.ToListAsync();
            return View(authors);
        }

        // GET: Authors/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var author = await _context.Authors
                .FirstOrDefaultAsync(m => m.AuId == id);

            if (author == null) return NotFound();

            return View(author);
        }
        // GET: Authors/Create
        public IActionResult Create()
        {
            // Supongamos que quieres un combo para los Estados existentes en la tabla
            var estados = _context.Authors
                .Select(a => a.State)
                .Distinct()
                .ToList();

            ViewBag.EstadosLista = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(estados);
            return View();
        }

        // POST: Authors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            // Forzamos valores que no vienen del formulario para que pase la validación de la BD
            author.Contract = true;
            author.CreatedAt = DateTime.Now;
            author.CreatedBy = "Alan_App";
            author.IsActive = true;

            if (ModelState.IsValid)
            {
                _context.Add(author);
                await _context.SaveChangesAsync(); // Esto impacta el puerto 1436
                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        // GET: Authors/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: Authors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Author author)
        {
            if (id != author.AuId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    author.UpdatedBy = "Alan_App";
                    author.UpdatedAt = DateTime.Now;
                    _context.Update(author);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AuthorExists(author.AuId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        // GET: Authors/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var author = await _context.Authors.FirstOrDefaultAsync(m => m.AuId == id);
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: Authors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                // Puedes optar por Borrado Físico:
                //_context.Authors.Remove(author);

                // O Borrado Lógico (recomendado por tus campos de auditoría):
                author.IsActive = false;
                author.DeletedAt = DateTime.Now;
                _context.Update(author);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AuthorExists(string id) => _context.Authors.Any(e => e.AuId == id);
    }
}
