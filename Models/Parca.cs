using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StokTakipSistemi.Models
{
    public class Parca
    {
        public int ParcaID { get; set; }

        [Required(ErrorMessage = "Parça kodu zorunludur.")]
        [StringLength(50, ErrorMessage = "Parça kodu en fazla 50 karakter olabilir.")]
        public string ParcaKodu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parça adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Parça adı en fazla 150 karakter olabilir.")]
        public string ParcaAdi { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        public string? Aciklama { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999, ErrorMessage = "Birim fiyat negatif olamaz.")]
        public decimal BirimFiyat { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı negatif olamaz.")]
        public int StokMiktari { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Kritik eşik negatif olamaz.")]
        public int KritikEsik { get; set; }

        [Required(ErrorMessage = "Birim tipi zorunludur.")]
        [StringLength(30, ErrorMessage = "Birim tipi en fazla 30 karakter olabilir.")]
        public string BirimTipi { get; set; } = "Adet";
        

        [StringLength(50, ErrorMessage = "Raf konumu en fazla 50 karakter olabilir.")]
        public string? RafKonumu { get; set; }

        //Mail ekleme 
        public bool AktifMi { get; set; } = true;

        // Mail zaten gönderildiyse tekrar göndermeyi engeller; stok normale çıkınca sıfırlanır
        public bool KritikUyariGonderildi { get; set; } = false;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public int KategoriID { get; set; }

        public Kategori? Kategori { get; set; }

        public int? TedarikciID { get; set; }

        public Tedarikci? Tedarikci { get; set; }

        public int? DepoID { get; set; }

        [ForeignKey("DepoID")]
        public Depo? Depo { get; set; }

        public List<StokHareketleri>? StokHareketleri { get; set; }
    }
}