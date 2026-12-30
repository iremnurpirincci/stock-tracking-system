using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StokTakipSistemi.Models
{
    public class UretilenSistem
    {
        public int UretilenSistemID { get; set; }

        [Required(ErrorMessage = "Sistem adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Sistem adı en fazla 150 karakter olabilir.")]
        public string SistemAdi { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Aciklama { get; set; }

        public DateTime UretimTarihi { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999, ErrorMessage = "Satış fiyatı negatif olamaz.")]
        public decimal SatisFiyati { get; set; }

        [Required(ErrorMessage = "Para birimi zorunludur.")]
        [StringLength(10)]
        public string ParaBirimi { get; set; } = "TRY";

        [Required(ErrorMessage = "Durum seçimi zorunludur.")]
        [StringLength(20)]
        public string Durum { get; set; } = "Üretildi";

        [Column(TypeName = "decimal(18,2)")]
        public decimal ToplamMaliyet { get; set; }

        public bool AktifMi { get; set; } = true;

        // Parçalar iade edildikten sonra tekrar iade edilmesini önler
        public bool ParcalarIadeEdildi { get; set; } = false;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public List<UretilenSistemParca>? SistemParcalar { get; set; }
        public List<UretilenSistemLog>? Loglar { get; set; }
    }
}
