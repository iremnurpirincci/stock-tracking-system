using StokTakipSistemi.Models;

namespace StokTakipSistemi.ViewModels
{
    public class DashboardViewModel
    {
        public int ToplamParcaSayisi { get; set; }
        public int ToplamKategoriSayisi { get; set; }
        public int ToplamTedarikciSayisi { get; set; }
        public int ToplamDepoSayisi { get; set; }
        public int KritikStokSayisi { get; set; }
        public int StoktaOlmayanSayisi { get; set; }
        public int PasifParcaSayisi { get; set; }

        public int NormalStokSayisi { get; set; }

        public List<string> KategoriAdlari { get; set; } = new();
        public List<int> KategoriParcaSayilari { get; set; } = new();

        public List<Parca> KritikParcalar { get; set; } = new();
        public List<StokHareketleri> SonStokHareketleri { get; set; } = new();
    }
}

//Sadece ekrana veri taşımak için. Veitabanı tablosu değil. O yüzden ayrı klasörde.