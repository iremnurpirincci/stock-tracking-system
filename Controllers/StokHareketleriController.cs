using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;
using StokTakipSistemi.Services;

namespace StokTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StokHareketleriController : Controller
    {
        private readonly UygulamaDbContext _context;
        private readonly IEmailService _emailService;

        public StokHareketleriController(UygulamaDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index() //Tüm stok hareketlerini listeler
        {
            var hareketler = await _context.StokHareketleri
                .Include(s => s.Parca)
                .OrderByDescending(s => s.HareketTarihi)
                .ToListAsync();

            return View(hareketler);
        }

        public IActionResult Create() //boş form açar ve dropdown'ları doldurur.
        {
            DropdownlariDoldur();
            return View();
        }

//Asıl iş burada olur. Seçilen parçayı bulur - hareket tipine bakar - stok artırılacak mı azaltılacak mı karar verir
//yetersiz stok varsa işlemi iptel eder -hareket kaydını siler - parçanın stok miktarını günceller - veritabanına kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StokHareketleri stokHareketleri)
        {
            var parca = await _context.Parcalar.FindAsync(stokHareketleri.ParcaID);

            if (parca == null)
            {
                ModelState.AddModelError("", "Seçilen parça bulunamadı.");
            }

            if (ModelState.IsValid && parca != null)
            {
                if (stokHareketleri.HareketTipi == "Giriş" || stokHareketleri.HareketTipi == "İade")
                {
                    parca.StokMiktari += stokHareketleri.Miktar;
                }
                else if (stokHareketleri.HareketTipi == "Üretime Çıkış" || stokHareketleri.HareketTipi == "Hurda / Fire")
                {
                    if (parca.StokMiktari < stokHareketleri.Miktar)
                    {
                        ModelState.AddModelError("", "Yetersiz stok. Bu işlem gerçekleştirilemez.");
                        DropdownlariDoldur(stokHareketleri.ParcaID, stokHareketleri.HareketTipi);
                        return View(stokHareketleri);
                    }

                    parca.StokMiktari -= stokHareketleri.Miktar;
                }
                else if (stokHareketleri.HareketTipi == "Sayım Düzeltme")
                {
                    parca.StokMiktari = stokHareketleri.Miktar;
                }

                _context.StokHareketleri.Add(stokHareketleri);
                _context.Parcalar.Update(parca);

                await _context.SaveChangesAsync();

                await KritikStokKontrolEtAsync(parca);

                if ((stokHareketleri.HareketTipi == "Üretime Çıkış" || stokHareketleri.HareketTipi == "Hurda / Fire")
                    && parca.KritikEsik > 0
                    && stokHareketleri.Miktar >= 3 * parca.KritikEsik)
                {
                    TempData["AnomalyUyarisi"] = $"{parca.ParcaAdi} ({parca.ParcaKodu}) için olağandışı stok çıkışı tespit edildi. Çıkış miktarı: {stokHareketleri.Miktar}, Kritik eşik: {parca.KritikEsik}";
                }

                TempData["BasariMesaji"] = "Stok hareketi başarıyla kaydedildi.";
                return RedirectToAction(nameof(Index));
            }

            DropdownlariDoldur(stokHareketleri.ParcaID, stokHareketleri.HareketTipi);
            return View(stokHareketleri);
        }

        private async Task KritikStokKontrolEtAsync(Parca parca)
        {
            if (parca.StokMiktari <= parca.KritikEsik && !parca.KritikUyariGonderildi)
            {
                try
                {
                    await _emailService.KritikStokMailiGonderAsync(
                        parca.ParcaAdi, parca.ParcaKodu, parca.StokMiktari, parca.KritikEsik);
                    parca.KritikUyariGonderildi = true;
                }
                catch (Exception ex)
                {
                    // Mail gönderilemese bile stok hareketi iptal edilmez
                    var logger = HttpContext.RequestServices.GetRequiredService<ILogger<StokHareketleriController>>();
                    logger.LogError(ex, "Kritik stok maili gönderilemedi: {ParcaKodu}", parca.ParcaKodu);
                }
                _context.Parcalar.Update(parca);
                await _context.SaveChangesAsync();
            }
            else if (parca.StokMiktari > parca.KritikEsik && parca.KritikUyariGonderildi)
            {
                parca.KritikUyariGonderildi = false;
                _context.Parcalar.Update(parca);
                await _context.SaveChangesAsync();
            }
        }

        private void DropdownlariDoldur(object? seciliParca = null, object? seciliHareketTipi = null)
        {
            ViewBag.ParcaID = new SelectList(_context.Parcalar.OrderBy(p => p.ParcaAdi), "ParcaID", "ParcaAdi", seciliParca);

            var hareketTipleri = new List<string>
            {
                "Giriş",
                "Üretime Çıkış",
                "İade",
                "Sayım Düzeltme",
                "Hurda / Fire"
            };

            ViewBag.HareketTipi = new SelectList(hareketTipleri, seciliHareketTipi);
        }
    }
}