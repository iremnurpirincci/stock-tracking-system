using StokTakipSistemi.Models;

namespace StokTakipSistemi.ViewModels
{
    public class KarAnaliziViewModel
    {
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public string? DurumFiltresi { get; set; }

        public List<SistemKarDetay> SistemKarlari { get; set; } = new();

        public decimal ToplamSatisTutari { get; set; }
        public decimal ToplamMaliyet { get; set; }
        public decimal ToplamKar { get; set; }
        public decimal OrtalamaKarMarji { get; set; }

        public SistemKarDetay? EnKarliSistem { get; set; }
        public SistemKarDetay? EnAzKarliSistem { get; set; }

        // Chart.js için JSON'a dönüştürülecek veriler
        public List<string> GrafikEtiketleri { get; set; } = new();
        public List<decimal> GrafikSatisFiyatlari { get; set; } = new();
        public List<decimal> GrafikMaliyetler { get; set; } = new();
        public List<decimal> GrafikKarlar { get; set; } = new();
        public List<decimal> GrafikMarjlar { get; set; } = new();
    }

    public class SistemKarDetay
    {
        public UretilenSistem Sistem { get; set; } = null!;
        public decimal BirimKar { get; set; }
        public decimal KarMarji { get; set; }   // %
        public decimal MarkUp { get; set; }     // %
    }
}
