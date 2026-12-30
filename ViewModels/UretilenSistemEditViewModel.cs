using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.ViewModels
{
    public class UretilenSistemEditViewModel
    {
        public int UretilenSistemID { get; set; }

        [Required(ErrorMessage = "Sistem adı zorunludur.")]
        [StringLength(150)]
        public string SistemAdi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Range(0, 999999999, ErrorMessage = "Satış fiyatı negatif olamaz.")]
        public decimal SatisFiyati { get; set; }

        [Required(ErrorMessage = "Para birimi zorunludur.")]
        public string ParaBirimi { get; set; } = "TRY";

        [Required(ErrorMessage = "Durum seçimi zorunludur.")]
        public string Durum { get; set; } = "Üretildi";

        public bool IadeEt { get; set; } = false;

        // Salt okunur — view'da bilgi göstermek için
        public string EskiDurum { get; set; } = string.Empty;
        public bool ParcalarIadeEdildi { get; set; }
        public decimal ToplamMaliyet { get; set; }
    }
}
