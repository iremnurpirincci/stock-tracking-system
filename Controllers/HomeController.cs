using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.ViewModels;
using System.Diagnostics;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly UygulamaDbContext _context;

    public HomeController(UygulamaDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var normalStokSayisi = await _context.Parcalar
            .CountAsync(p => p.AktifMi && p.StokMiktari > p.KritikEsik);

        var kritikStokSayisi = await _context.Parcalar
            .CountAsync(p => p.AktifMi && p.StokMiktari > 0 && p.StokMiktari <= p.KritikEsik);

        var stoktaOlmayanSayisi = await _context.Parcalar
            .CountAsync(p => p.AktifMi && p.StokMiktari == 0);

        var pasifParcaSayisi = await _context.Parcalar
            .CountAsync(p => !p.AktifMi);

        var kategoriDagilimi = await _context.Parcalar
            .Include(p => p.Kategori)
            .Where(p => p.Kategori != null)
            .GroupBy(p => p.Kategori!.KategoriAdi)
            .Select(g => new
            {
                KategoriAdi = g.Key,
                ParcaSayisi = g.Count()
            })
            .OrderByDescending(x => x.ParcaSayisi)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            ToplamParcaSayisi = await _context.Parcalar.CountAsync(),
            ToplamKategoriSayisi = await _context.Kategoriler.CountAsync(),
            ToplamTedarikciSayisi = await _context.Tedarikciler.CountAsync(),
            ToplamDepoSayisi = await _context.Depolar.CountAsync(),

            NormalStokSayisi = normalStokSayisi,
            KritikStokSayisi = kritikStokSayisi,
            StoktaOlmayanSayisi = stoktaOlmayanSayisi,
            PasifParcaSayisi = pasifParcaSayisi,

            KritikParcalar = await _context.Parcalar
                .Include(p => p.Kategori)
                .Include(p => p.Tedarikci)
                .Include(p => p.Depo)
                .Where(p => p.AktifMi && p.StokMiktari > 0 && p.StokMiktari <= p.KritikEsik)
                .OrderBy(p => p.StokMiktari)
                .Take(5)
                .ToListAsync(),

            SonStokHareketleri = await _context.StokHareketleri
                .Include(s => s.Parca)
                .OrderByDescending(s => s.HareketTarihi)
                .Take(5)
                .ToListAsync(),

            KategoriAdlari = kategoriDagilimi.Select(x => x.KategoriAdi).ToList(),
            KategoriParcaSayilari = kategoriDagilimi.Select(x => x.ParcaSayisi).ToList()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
