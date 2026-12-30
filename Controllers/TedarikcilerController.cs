using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers
{
    [Authorize]
    public class TedarikcilerController : Controller
    {
        private readonly UygulamaDbContext _context;

        public TedarikcilerController(UygulamaDbContext context)
        {
            _context = context;
        }

        //tüm tedarikçileri listeler
        public async Task<IActionResult> Index()
        {
            var tedarikciler = await _context.Tedarikciler
                .OrderBy(t => t.FirmaAdi)
                .ToListAsync();

            return View(tedarikciler);
        }

        //Tedarikçi detayı
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var tedarikci = await _context.Tedarikciler
                .FirstOrDefaultAsync(t => t.TedarikciID == id);

            if (tedarikci == null)
                return NotFound();

            return View(tedarikci);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tedarikci tedarikci)
        {
            if (ModelState.IsValid)
            {
                _context.Tedarikciler.Add(tedarikci);
                await _context.SaveChangesAsync();

                TempData["BasariMesaji"] = "Tedarikçi başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            return View(tedarikci);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var tedarikci = await _context.Tedarikciler.FindAsync(id);

            if (tedarikci == null)
                return NotFound();

            return View(tedarikci);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tedarikci tedarikci)
        {
            if (id != tedarikci.TedarikciID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Tedarikciler.Update(tedarikci);
                    await _context.SaveChangesAsync();

                    TempData["BasariMesaji"] = "Tedarikçi başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TedarikciExists(tedarikci.TedarikciID))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(tedarikci);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var tedarikci = await _context.Tedarikciler
                .FirstOrDefaultAsync(t => t.TedarikciID == id);

            if (tedarikci == null)
                return NotFound();

            return View(tedarikci);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tedarikci = await _context.Tedarikciler.FindAsync(id);

            if (tedarikci != null)
            {
                _context.Tedarikciler.Remove(tedarikci);
                await _context.SaveChangesAsync();
                TempData["BasariMesaji"] = "Tedarikçi başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TedarikciExists(int id)
        {
            return _context.Tedarikciler.Any(e => e.TedarikciID == id);
        }
    }
}