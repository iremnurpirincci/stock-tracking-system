using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;
using StokTakipSistemi.ViewModels;

namespace StokTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KarAnaliziController : Controller
    {
        private readonly UygulamaDbContext _context;

        public KarAnaliziController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? baslangic, DateTime? bitis, string? durum)
        {
            var vm = await HesaplaAsync(baslangic, bitis, durum);

            ViewBag.Baslangic = baslangic?.ToString("yyyy-MM-dd");
            ViewBag.Bitis = bitis?.ToString("yyyy-MM-dd");
            ViewBag.DurumListesi = new SelectList(
                new[] { "Üretildi", "Stokta", "Satıldı", "İptal" },
                durum
            );

            return View(vm);
        }

        public async Task<IActionResult> ExportExcel(DateTime? baslangic, DateTime? bitis, string? durum)
        {
            var vm = await HesaplaAsync(baslangic, bitis, durum);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Kâr Analizi");

            // Başlık satırı
            string[] basliklar = { "Sistem Adı", "Üretim Tarihi", "Durum", "Toplam Maliyet", "Satış Fiyatı", "Para Birimi", "Birim Kâr", "Kâr Marjı (%)", "Mark-Up (%)" };
            for (int i = 0; i < basliklar.Length; i++)
            {
                var hucre = ws.Cell(1, i + 1);
                hucre.Value = basliklar[i];
                hucre.Style.Font.Bold = true;
                hucre.Style.Fill.BackgroundColor = XLColor.FromArgb(33, 37, 41);
                hucre.Style.Font.FontColor = XLColor.White;
                hucre.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            // Veri satırları
            for (int i = 0; i < vm.SistemKarlari.Count; i++)
            {
                var d = vm.SistemKarlari[i];
                int row = i + 2;

                ws.Cell(row, 1).Value = d.Sistem.SistemAdi;
                ws.Cell(row, 2).Value = d.Sistem.UretimTarihi.ToString("dd.MM.yyyy");
                ws.Cell(row, 3).Value = d.Sistem.Durum;
                ws.Cell(row, 4).Value = (double)d.Sistem.ToplamMaliyet;
                ws.Cell(row, 5).Value = (double)d.Sistem.SatisFiyati;
                ws.Cell(row, 6).Value = d.Sistem.ParaBirimi;
                ws.Cell(row, 7).Value = (double)d.BirimKar;
                ws.Cell(row, 8).Value = (double)Math.Round(d.KarMarji, 2);
                ws.Cell(row, 9).Value = (double)Math.Round(d.MarkUp, 2);

                // Kâr negatifse kırmızı, pozitifse yeşil
                var karHucre = ws.Cell(row, 7);
                karHucre.Style.Font.FontColor = d.BirimKar >= 0 ? XLColor.FromArgb(6, 95, 70) : XLColor.FromArgb(153, 27, 27);
            }

            // Özet satırı
            int ozRow = vm.SistemKarlari.Count + 3;
            ws.Cell(ozRow, 1).Value = "TOPLAM / ORTALAMA";
            ws.Cell(ozRow, 1).Style.Font.Bold = true;
            ws.Cell(ozRow, 4).Value = (double)vm.ToplamMaliyet;
            ws.Cell(ozRow, 5).Value = (double)vm.ToplamSatisTutari;
            ws.Cell(ozRow, 7).Value = (double)vm.ToplamKar;
            ws.Cell(ozRow, 8).Value = (double)Math.Round(vm.OrtalamaKarMarji, 2);
            ws.Row(ozRow).Style.Font.Bold = true;
            ws.Row(ozRow).Style.Fill.BackgroundColor = XLColor.LightGray;

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var dosyaAdi = $"kar-analizi-{DateTime.Now:yyyyMMdd-HHmm}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                dosyaAdi);
        }

        public async Task<IActionResult> ExportPdf(DateTime? baslangic, DateTime? bitis, string? durum)
        {
            var vm = await HesaplaAsync(baslangic, bitis, durum);

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1.5f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Kâr Analizi Raporu")
                            .FontSize(16).Bold().AlignCenter();
                        col.Item().Text($"Oluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(8).AlignCenter().FontColor(Colors.Grey.Medium);
                        col.Item().PaddingBottom(8);
                    });

                    page.Content().Column(col =>
                    {
                        // Özet kutular
                        col.Item().Row(row =>
                        {
                            OzetKutu(row, "Toplam Satış", $"{vm.ToplamSatisTutari:N2} TRY");
                            row.ConstantItem(6);
                            OzetKutu(row, "Toplam Maliyet", $"{vm.ToplamMaliyet:N2} TRY");
                            row.ConstantItem(6);
                            OzetKutu(row, "Net Kâr", $"{vm.ToplamKar:N2} TRY",
                                vm.ToplamKar >= 0 ? Colors.Green.Darken2 : Colors.Red.Darken2);
                            row.ConstantItem(6);
                            OzetKutu(row, "Ort. Kâr Marjı", $"%{vm.OrtalamaKarMarji:N1}");
                        });

                        col.Item().PaddingBottom(10);

                        // Tablo
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(3f);
                                cols.RelativeColumn(1.3f);
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(1.5f);
                                cols.RelativeColumn(1.5f);
                                cols.RelativeColumn(1.5f);
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(1.2f);
                            });

                            table.Header(header =>
                            {
                                void Baslik(string text) =>
                                    header.Cell()
                                        .Background(Colors.Grey.Darken3)
                                        .Padding(5)
                                        .Text(text).Bold().FontSize(8).FontColor(Colors.White);

                                Baslik("Sistem Adı");
                                Baslik("Üretim Tarihi");
                                Baslik("Durum");
                                Baslik("Maliyet");
                                Baslik("Satış Fiyatı");
                                Baslik("Birim Kâr");
                                Baslik("Kâr Marjı");
                                Baslik("Mark-Up");
                            });

                            bool sarSira = false;
                            foreach (var d in vm.SistemKarlari)
                            {
                                var bg = sarSira ? Colors.Grey.Lighten4 : Colors.White;
                                sarSira = !sarSira;

                                void Hucre(string text, string? renk = null)
                                {
                                    var cell = table.Cell().Background(bg).Padding(4);
                                    var txt = cell.Text(text).FontSize(8);
                                    if (renk != null) txt.FontColor(renk);
                                }

                                Hucre(d.Sistem.SistemAdi);
                                Hucre(d.Sistem.UretimTarihi.ToString("dd.MM.yyyy"));
                                Hucre(d.Sistem.Durum);
                                Hucre($"{d.Sistem.ToplamMaliyet:N2}");
                                Hucre($"{d.Sistem.SatisFiyati:N2} {d.Sistem.ParaBirimi}");
                                Hucre($"{d.BirimKar:N2}",
                                    d.BirimKar >= 0 ? Colors.Green.Darken2 : Colors.Red.Darken2);
                                Hucre($"%{d.KarMarji:N1}");
                                Hucre($"%{d.MarkUp:N1}");
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Sayfa ");
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();

            var dosyaAdi = $"kar-analizi-{DateTime.Now:yyyyMMdd-HHmm}.pdf";
            return File(pdfBytes, "application/pdf", dosyaAdi);
        }

        private static void OzetKutu(RowDescriptor row, string baslik, string deger, string? renkOverride = null)
        {
            row.RelativeItem()
                .Border(1).BorderColor(Colors.Grey.Lighten2)
                .Padding(8)
                .Column(c =>
                {
                    c.Item().Text(baslik).Bold().FontSize(8).FontColor(Colors.Grey.Darken1);
                    var txt = c.Item().Text(deger).FontSize(11).Bold();
                    if (renkOverride != null) txt.FontColor(renkOverride);
                });
        }

        private async Task<KarAnaliziViewModel> HesaplaAsync(DateTime? baslangic, DateTime? bitis, string? durum)
        {
            var sorgu = _context.UretilenSistemler
                .Where(s => s.AktifMi)
                .AsQueryable();

            if (baslangic.HasValue)
                sorgu = sorgu.Where(s => s.UretimTarihi >= baslangic.Value);

            if (bitis.HasValue)
                sorgu = sorgu.Where(s => s.UretimTarihi <= bitis.Value.AddDays(1));

            if (!string.IsNullOrWhiteSpace(durum))
                sorgu = sorgu.Where(s => s.Durum == durum);

            var sistemler = await sorgu
                .OrderByDescending(s => s.UretimTarihi)
                .ToListAsync();

            var karDetaylar = sistemler.Select(s =>
            {
                var birimKar = s.SatisFiyati - s.ToplamMaliyet;
                var karMarji = s.SatisFiyati > 0 ? (birimKar / s.SatisFiyati) * 100 : 0;
                var markup = s.ToplamMaliyet > 0 ? (birimKar / s.ToplamMaliyet) * 100 : 0;

                return new SistemKarDetay
                {
                    Sistem = s,
                    BirimKar = birimKar,
                    KarMarji = Math.Round(karMarji, 2),
                    MarkUp = Math.Round(markup, 2)
                };
            }).ToList();

            return new KarAnaliziViewModel
            {
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis,
                DurumFiltresi = durum,
                SistemKarlari = karDetaylar,
                ToplamSatisTutari = karDetaylar.Sum(d => d.Sistem.SatisFiyati),
                ToplamMaliyet = karDetaylar.Sum(d => d.Sistem.ToplamMaliyet),
                ToplamKar = karDetaylar.Sum(d => d.BirimKar),
                OrtalamaKarMarji = karDetaylar.Any()
                    ? Math.Round(karDetaylar.Average(d => d.KarMarji), 2)
                    : 0,
                EnKarliSistem = karDetaylar.OrderByDescending(d => d.BirimKar).FirstOrDefault(),
                EnAzKarliSistem = karDetaylar.Count > 1
                    ? karDetaylar.OrderBy(d => d.BirimKar).FirstOrDefault()
                    : null,
                GrafikEtiketleri = karDetaylar.Select(d => d.Sistem.SistemAdi).ToList(),
                GrafikSatisFiyatlari = karDetaylar.Select(d => d.Sistem.SatisFiyati).ToList(),
                GrafikMaliyetler = karDetaylar.Select(d => d.Sistem.ToplamMaliyet).ToList(),
                GrafikKarlar = karDetaylar.Select(d => d.BirimKar).ToList(),
                GrafikMarjlar = karDetaylar.Select(d => d.KarMarji).ToList()
            };
        }
    }
}
