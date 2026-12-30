using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class StokHareketleri
    {
        public int Id { get; set; } 
        public int StokHareketiID { get; set; }

        [Required(ErrorMessage = "Parça seçimi zorunludur.")]
        public int ParcaID { get; set; }

        public Parca? Parca { get; set; }

        [Required(ErrorMessage = "Hareket tipi zorunludur.")]
        [StringLength(50)]
        public string HareketTipi { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Miktar 0'dan büyük olmalıdır.")]
        public int Miktar { get; set; }

        [StringLength(250)]
        public string? Aciklama { get; set; }

        [StringLength(50)]
        public string? ReferansNo { get; set; }

        public DateTime HareketTarihi { get; set; } = DateTime.Now;
    }
}