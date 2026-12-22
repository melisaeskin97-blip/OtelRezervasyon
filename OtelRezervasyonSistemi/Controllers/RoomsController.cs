
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonSistemi.Data;
using OtelRezervasyonSistemi.Models;

namespace OtelRezervasyonSistemi.Controllers
{
    public class RoomsController : Controller
    {
        private readonly OtelDbContext _context;

        public RoomsController(OtelDbContext context)
        {
            _context = context;
        }

        // Odaları listeleme
        public async Task<IActionResult> Index()
        {
            var odalar = await _context.Odalar.ToListAsync();
            return View(odalar);
        }

        // Yeni oda ekleme sayfasını açma
        public IActionResult Create()
        {
            return View();
        }

        // Yeni odayı kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Oda oda)
        {
            if (ModelState.IsValid)
            {
                _context.Odalar.Add(oda);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(oda);
        }

        // Oda düzenleme sayfasını açma
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var oda = await _context.Odalar.FindAsync(id);

            if (oda == null)
            {
                return NotFound();
            }

            return View(oda);
        }

        // Düzenlenen oda bilgilerini kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Oda oda)
        {
            if (id != oda.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(oda);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(oda);
        }

        // Oda silme onay sayfası
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var oda = await _context.Odalar
                .FirstOrDefaultAsync(o => o.Id == id);

            if (oda == null)
            {
                return NotFound();
            }

            return View(oda);
        }

        // Silme işlemini gerçekleştirme
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var oda = await _context.Odalar.FindAsync(id);

            if (oda != null)
            {
                _context.Odalar.Remove(oda);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}