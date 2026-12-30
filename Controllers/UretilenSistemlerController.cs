using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;
using StokTakipSistemi.ViewModels;
using System.Text.Json;

namespace StokTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UretilenSistemlerController : Controller
    {
        private readonly UygulamaDbContext _context;

        public UretilenSistemlerController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? aramaMetni, string? durum, DateTime? baslangic, DateTime? bitis)
        {
            var sorgu = _context.UretilenSistemler
                .Where(s => s.AktifMi)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(aramaMetni))
                sorgu = sorgu.Where(s => s.SistemAdi.Contains(aramaMetni));

            if (!string.IsNullOrWhiteSpace(durum))
                sorgu = sorgu.Where(s => s.Durum == durum);

            if (baslangic.HasValue)
                sorgu = sorgu.Where(s => s.UretimTarihi >= baslangic.Value);

            if (bitis.HasValue)
                sorgu = sorgu.Where(s => s.UretimTarihi <= bitis.Value.AddDays(0));

            var sistemler = await sorgu
                .OrderByDescending(s => s.UretimTarihi)
                .ToListAsync();

            ViewBag.AramaMetni = aramaMetni;
            ViewBag.Durum = durum;
            ViewBag.Baslangic = baslangic?.ToString("yyyy-MM-dd");
            ViewBag.Bitis = bitis?.ToString("yyyy-MM-dd");
            ViewBag.DurumListesi = new SelectList(new[] { "Üretildi", "Stokta", "Satıldı", "İptal" }, durum);

            return View(sistemler);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sistem = await _context.UretilenSistemler
                .Include(s => s.SistemParcalar!)
                    .ThenInclude(sp => sp.Parca)
                .Include(s => s.Loglar!.OrderByDescending(l => l.Tarih))
                .FirstOrDefaultAsync(s => s.UretilenSistemID == id && s.AktifMi);

            if (sistem == null) return NotFound();

            return View(sistem);
        }

        public async Task<IActionResult> Create()
        {
            await DoldurParcaJsonAsync();
            DropdownlariDoldur();
            return View(new UretilenSistemCreateViewModel { UretimTarihi = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UretilenSistemCreateViewModel vm)
        {
            if (!vm.Parcalar.Any())
                ModelState.AddModelError("", "En az bir parça eklenmelidir.");

            if (vm.Parcalar.GroupBy(p => p.ParcaID).Any(g => g.Count() > 1))
                ModelState.AddModelError("", "Aynı parça birden fazla satırda eklenemez. Adeti tek satırda güncelleyin.");

            // Stok ve varlık doğrulaması
            var parcaMap = new Dictionary<int, Parca>();
            if (ModelState.IsValid)
            {
                foreach (var sp in vm.Parcalar)
                {
                    var parca = await _context.Parcalar.FindAsync(sp.ParcaID);
                    if (parca == null)
                    {
                        ModelState.AddModelError("", $"Seçilen parça bulunamadı (ID: {sp.ParcaID}).");
                        break;
                    }
                    if (parca.StokMiktari < sp.Adet)
                    {
                        ModelState.AddModelError("", $"'{parca.ParcaAdi}' için yeterli stok yok. Mevcut: {parca.StokMiktari}, İstenen: {sp.Adet}.");
                        break;
                    }
                    parcaMap[sp.ParcaID] = parca;
                }
            }

            if (ModelState.IsValid && parcaMap.Count == vm.Parcalar.Count)
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var sistem = new UretilenSistem
                    {
                        SistemAdi = vm.SistemAdi,
                        Aciklama = vm.Aciklama,
                        UretimTarihi = vm.UretimTarihi,
                        SatisFiyati = vm.SatisFiyati,
                        ParaBirimi = vm.ParaBirimi,
                        Durum = "Üretildi",
                        AktifMi = true,
                        OlusturmaTarihi = DateTime.Now
                    };

                    decimal toplamMaliyet = 0;
                    var sistemParcalar = new List<UretilenSistemParca>();

                    foreach (var sp in vm.Parcalar)
                    {
                        var parca = parcaMap[sp.ParcaID];
                        var satirToplami = parca.BirimFiyat * sp.Adet;
                        toplamMaliyet += satirToplami;

                        sistemParcalar.Add(new UretilenSistemParca
                        {
                            ParcaID = sp.ParcaID,
                            Adet = sp.Adet,
                            BirimMaliyet = parca.BirimFiyat,   // snapshot
                            SatirToplami = satirToplami
                        });

                        parca.StokMiktari -= sp.Adet;
                        _context.Parcalar.Update(parca);

                        _context.StokHareketleri.Add(new StokHareketleri
                        {
                            ParcaID = sp.ParcaID,
                            HareketTipi = "Üretime Çıkış",
                            Miktar = sp.Adet,
                            Aciklama = $"Sistem üretimi: {vm.SistemAdi}",
                            HareketTarihi = DateTime.Now
                        });
                    }

                    sistem.ToplamMaliyet = toplamMaliyet;
                    sistem.SistemParcalar = sistemParcalar;

                    _context.UretilenSistemler.Add(sistem);
                    await _context.SaveChangesAsync();

                    _context.UretilenSistemLoglari.Add(new UretilenSistemLog
                    {
                        UretilenSistemID = sistem.UretilenSistemID,
                        Aksiyon = "Oluşturuldu",
                        Aciklama = $"{vm.Parcalar.Count} parça kullanılarak üretildi. Toplam maliyet: {toplamMaliyet:N2} {vm.ParaBirimi}",
                        Tarih = DateTime.Now,
                        KullaniciAdi = User.Identity?.Name ?? "Sistem"
                    });
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    TempData["BasariMesaji"] = $"'{sistem.SistemAdi}' sistemi başarıyla oluşturuldu. Parçalar stoktan düşüldü.";
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Sistem oluşturulurken beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.");
                }
            }

            await DoldurParcaJsonAsync();
            DropdownlariDoldur();
            return View(vm);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sistem = await _context.UretilenSistemler
                .FirstOrDefaultAsync(s => s.UretilenSistemID == id && s.AktifMi);

            if (sistem == null) return NotFound();

            var vm = new UretilenSistemEditViewModel
            {
                UretilenSistemID = sistem.UretilenSistemID,
                SistemAdi = sistem.SistemAdi,
                Aciklama = sistem.Aciklama,
                SatisFiyati = sistem.SatisFiyati,
                ParaBirimi = sistem.ParaBirimi,
                Durum = sistem.Durum,
                EskiDurum = sistem.Durum,
                ParcalarIadeEdildi = sistem.ParcalarIadeEdildi,
                ToplamMaliyet = sistem.ToplamMaliyet
            };

            DropdownlariDoldur(vm.Durum, vm.ParaBirimi);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UretilenSistemEditViewModel vm)
        {
            if (id != vm.UretilenSistemID) return NotFound();

            if (ModelState.IsValid)
            {
                var sistem = await _context.UretilenSistemler
                    .Include(s => s.SistemParcalar!)
                        .ThenInclude(sp => sp.Parca)
                    .FirstOrDefaultAsync(s => s.UretilenSistemID == id && s.AktifMi);

                if (sistem == null) return NotFound();

                var eskiDurum = sistem.Durum;
                sistem.SistemAdi = vm.SistemAdi;
                sistem.Aciklama = vm.Aciklama;
                sistem.SatisFiyati = vm.SatisFiyati;
                sistem.ParaBirimi = vm.ParaBirimi;
                sistem.Durum = vm.Durum;

                var logAciklama = $"Durum: {eskiDurum} → {vm.Durum}";

                // Sadece yeni iptal edildiyse ve parçalar henüz iade edilmediyse stok iadesi yap
                if (vm.Durum == "İptal" && eskiDurum != "İptal" && vm.IadeEt && !sistem.ParcalarIadeEdildi)
                {
                    foreach (var sp in sistem.SistemParcalar ?? new List<UretilenSistemParca>())
                    {
                        if (sp.Parca != null)
                        {
                            sp.Parca.StokMiktari += sp.Adet;
                            _context.Parcalar.Update(sp.Parca);
                        }

                        _context.StokHareketleri.Add(new StokHareketleri
                        {
                            ParcaID = sp.ParcaID,
                            HareketTipi = "İade",
                            Miktar = sp.Adet,
                            Aciklama = $"Sistem iptali iadesi: {sistem.SistemAdi}",
                            HareketTarihi = DateTime.Now
                        });
                    }

                    sistem.ParcalarIadeEdildi = true;
                    logAciklama += "; Parçalar stoğa iade edildi.";
                }

                _context.UretilenSistemler.Update(sistem);

                _context.UretilenSistemLoglari.Add(new UretilenSistemLog
                {
                    UretilenSistemID = sistem.UretilenSistemID,
                    Aksiyon = "Güncellendi",
                    Aciklama = logAciklama,
                    Tarih = DateTime.Now,
                    KullaniciAdi = User.Identity?.Name ?? "Sistem"
                });

                await _context.SaveChangesAsync();

                TempData["BasariMesaji"] = "Sistem başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            DropdownlariDoldur(vm.Durum, vm.ParaBirimi);
            return View(vm);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sistem = await _context.UretilenSistemler
                .Include(s => s.SistemParcalar!)
                    .ThenInclude(sp => sp.Parca)
                .FirstOrDefaultAsync(s => s.UretilenSistemID == id && s.AktifMi);

            if (sistem == null) return NotFound();

            return View(sistem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, bool iadeEt = false)
        {
            var sistem = await _context.UretilenSistemler
                .Include(s => s.SistemParcalar!)
                    .ThenInclude(sp => sp.Parca)
                .FirstOrDefaultAsync(s => s.UretilenSistemID == id && s.AktifMi);

            if (sistem == null) return NotFound();

            var parçalarIadeEdildi = false;

            if (iadeEt && !sistem.ParcalarIadeEdildi)
            {
                foreach (var sp in sistem.SistemParcalar ?? new List<UretilenSistemParca>())
                {
                    if (sp.Parca != null)
                    {
                        sp.Parca.StokMiktari += sp.Adet;
                        _context.Parcalar.Update(sp.Parca);
                    }

                    _context.StokHareketleri.Add(new StokHareketleri
                    {
                        ParcaID = sp.ParcaID,
                        HareketTipi = "İade",
                        Miktar = sp.Adet,
                        Aciklama = $"Sistem silme iadesi: {sistem.SistemAdi}",
                        HareketTarihi = DateTime.Now
                    });
                }
                parçalarIadeEdildi = true;
            }

            sistem.AktifMi = false;

            _context.UretilenSistemLoglari.Add(new UretilenSistemLog
            {
                UretilenSistemID = sistem.UretilenSistemID,
                Aksiyon = "Silindi (Pasife Alındı)",
                Aciklama = parçalarIadeEdildi
                    ? "Sistem pasife alındı; parçalar stoğa iade edildi."
                    : "Sistem pasife alındı.",
                Tarih = DateTime.Now,
                KullaniciAdi = User.Identity?.Name ?? "Sistem"
            });

            await _context.SaveChangesAsync();

            TempData["BasariMesaji"] = "Sistem başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetParcaBilgi(int id)
        {
            var parca = await _context.Parcalar
                .Where(p => p.ParcaID == id && p.AktifMi)
                .Select(p => new
                {
                    p.ParcaAdi,
                    p.BirimFiyat,
                    p.StokMiktari,
                    p.BirimTipi
                })
                .FirstOrDefaultAsync();

            if (parca == null) return NotFound();

            return Json(parca);
        }

        private async Task DoldurParcaJsonAsync()
        {
            var parcalar = await _context.Parcalar
                .Where(p => p.AktifMi)
                .OrderBy(p => p.ParcaAdi)
                .Select(p => new { id = p.ParcaID, ad = p.ParcaAdi })
                .ToListAsync();

            ViewBag.ParcaJsonList = JsonSerializer.Serialize(parcalar);
        }

        private void DropdownlariDoldur(object? seciliDurum = null, object? seciliParaBirimi = null)
        {
            ViewBag.DurumListesi = new SelectList(
                new[] { "Üretildi", "Stokta", "Satıldı", "İptal" },
                seciliDurum
            );

            ViewBag.ParaBirimleri = new SelectList(
                new[] { "TRY", "USD", "EUR", "GBP" },
                seciliParaBirimi
            );
        }
    }
}
