using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers
{
    [Authorize]
    public class ParcalarController : Controller
    {
        private readonly UygulamaDbContext _context;

        public ParcalarController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string aramaMetni, int? kategoriId, bool sadeceAktif = false)
        {
            var sorgu = _context.Parcalar
                .Include(p => p.Kategori)
                .Include(p => p.Tedarikci)
                .Include(p => p.Depo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                sorgu = sorgu.Where(p =>
                    p.ParcaAdi.Contains(aramaMetni) ||
                    p.ParcaKodu.Contains(aramaMetni));
            }

            if (kategoriId.HasValue && kategoriId.Value > 0)
            {
                sorgu = sorgu.Where(p => p.KategoriID == kategoriId.Value);
            }

            if (sadeceAktif)
            {
                sorgu = sorgu.Where(p => p.AktifMi);
            }

            var parcalar = await sorgu
                .OrderBy(p => p.AktifMi ? 0 : 1) // aktifler önce
                .ThenBy(p => p.StokMiktari == 0 ? 0 : p.StokMiktari <= p.KritikEsik ? 1 : 2) // stok yok, kritik, normal
                .ThenBy(p => p.ParcaAdi)
                .ToListAsync();

            ViewBag.AramaMetni = aramaMetni;
            ViewBag.KategoriId = kategoriId;
            ViewBag.SadeceAktif = sadeceAktif;

            ViewBag.Kategoriler = new SelectList(
                await _context.Kategoriler.OrderBy(k => k.KategoriAdi).ToListAsync(),
                "KategoriID",
                "KategoriAdi",
                kategoriId
            );

            return View(parcalar);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var parca = await _context.Parcalar
                .Include(p => p.Kategori)
                .Include(p => p.Tedarikci)
                .Include(p => p.Depo)
                .FirstOrDefaultAsync(p => p.ParcaID == id);

            if (parca == null)
                return NotFound();

            return View(parca);
        }

        public IActionResult Create()
        {
            DropdownlariDoldur();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Parca parca)
        {
            if (ModelState.IsValid)
            {
                _context.Parcalar.Add(parca);
                await _context.SaveChangesAsync();

                TempData["BasariMesaji"] = "Parça başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            DropdownlariDoldur(parca.KategoriID, parca.TedarikciID, parca.BirimTipi, parca.DepoID);
            return View(parca);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var parca = await _context.Parcalar.FindAsync(id);

            if (parca == null)
                return NotFound();

            DropdownlariDoldur(parca.KategoriID, parca.TedarikciID, parca.BirimTipi, parca.DepoID);
            return View(parca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Parca parca)
        {
            if (id != parca.ParcaID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parca);
                    await _context.SaveChangesAsync();

                    TempData["BasariMesaji"] = "Parça başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParcaExists(parca.ParcaID))
                        return NotFound();
                    else
                        throw;
                }
            }

            DropdownlariDoldur(parca.KategoriID, parca.TedarikciID, parca.BirimTipi, parca.DepoID);
            return View(parca);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var parca = await _context.Parcalar
                .Include(p => p.Kategori)
                .Include(p => p.Tedarikci)
                .Include(p => p.Depo)
                .FirstOrDefaultAsync(p => p.ParcaID == id);

            if (parca == null)
                return NotFound();

            // Kaç aktif sistemde kullanıldığını kontrol et
            var kullanimSayisi = await _context.UretilenSistemParcalar
                .CountAsync(usp => usp.ParcaID == id && usp.UretilenSistem!.AktifMi);

            ViewBag.KullanimSayisi = kullanimSayisi;

            return View(parca);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parca = await _context.Parcalar.FindAsync(id);

            if (parca != null)
            {
                var kullanimSayisi = await _context.UretilenSistemParcalar
                    .CountAsync(usp => usp.ParcaID == id && usp.UretilenSistem!.AktifMi);

                if (kullanimSayisi > 0)
                {
                    // Aktif sistemlerde kullanılıyor → soft delete
                    parca.AktifMi = false;
                    _context.Parcalar.Update(parca);
                    await _context.SaveChangesAsync();
                    TempData["BasariMesaji"] = $"Bu parça {kullanimSayisi} aktif sistemde kullanıldığından tamamen silinemedi; pasife alındı.";
                }
                else
                {
                    _context.Parcalar.Remove(parca);
                    await _context.SaveChangesAsync();
                    TempData["BasariMesaji"] = "Parça başarıyla silindi.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ParcaExists(int id)
        {
            return _context.Parcalar.Any(e => e.ParcaID == id);
        }

        private void DropdownlariDoldur(object? seciliKategori = null, object? seciliTedarikci = null, object? seciliBirim = null, object? seciliDepo = null)
{
    ViewBag.KategoriID = new SelectList(
        _context.Kategoriler.OrderBy(k => k.KategoriAdi),
        "KategoriID",
        "KategoriAdi",
        seciliKategori
    );

    ViewBag.TedarikciID = new SelectList(
        _context.Tedarikciler.Where(t => t.AktifMi).OrderBy(t => t.FirmaAdi),
        "TedarikciID",
        "FirmaAdi",
        seciliTedarikci
    );

    ViewBag.DepoID = new SelectList(
        _context.Depolar.Where(d => d.AktifMi).OrderBy(d => d.DepoAdi),
        "DepoID",
        "DepoAdi",
        seciliDepo
    );

    var birimler = new List<string> { "Adet", "Kg", "Metre", "Takım", "Kutu" };
    ViewBag.BirimTipi = new SelectList(birimler, seciliBirim);
}
    }
}