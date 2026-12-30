using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers
{
    [Authorize]
    public class KategorilerController : Controller
    {
        private readonly UygulamaDbContext _context;

        public KategorilerController(UygulamaDbContext context)
        {   //_context veritabına erişim aracı
            _context = context;
        }

        // Listeleme
        public async Task<IActionResult> Index() //Kategoriler listesini getirir.
        {
            var kategoriler = await _context.Kategoriler.ToListAsync(); //Yani kullanıcı kategoriler sayfasını açtığında burası çalışır.
            return View(kategoriler);
        }

        // Detay
        public async Task<IActionResult> Details(int? id) //id ile kategori bulma
        {
            if (id == null)
                return NotFound();

            var kategori = await _context.Kategoriler
                .FirstOrDefaultAsync(m => m.KategoriID == id);

            if (kategori == null)
                return NotFound();

            return View(kategori);
        }

        // Ekleme formu
        public IActionResult Create()
        {
            return View();
        }

        // Ekleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategori kategori) //Formdan genel veri kaydeder Create(Kategori kategori) kısmı
        {
            if (ModelState.IsValid)
            {
                _context.Add(kategori);
                await _context.SaveChangesAsync();
                TempData["BasariMesaji"] = "Kategori başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            return View(kategori);
        }

        // Güncelleme formu
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var kategori = await _context.Kategoriler.FindAsync(id);

            if (kategori == null)
                return NotFound();

            return View(kategori);
        }

        // Güncelleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Kategori kategori)
        {
            if (id != kategori.KategoriID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(kategori);
                    await _context.SaveChangesAsync();
                    TempData["BasariMesaji"] = "Kategori başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KategoriExists(kategori.KategoriID))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(kategori);
        }

        // Silme onay ekranı
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var kategori = await _context.Kategoriler
                .FirstOrDefaultAsync(m => m.KategoriID == id);

            if (kategori == null)
                return NotFound();

            return View(kategori);
        }

        // Silme işlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);

            if (kategori != null)
            {
                _context.Kategoriler.Remove(kategori);
                await _context.SaveChangesAsync();
                TempData["BasariMesaji"] = "Kategori başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool KategoriExists(int id)
        {
            return _context.Kategoriler.Any(e => e.KategoriID == id);
        }
    }
}