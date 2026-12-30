using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.ViewModels
{
    public class UretilenSistemCreateViewModel
    {
        [Required(ErrorMessage = "Sistem adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Sistem adı en fazla 150 karakter olabilir.")]
        public string SistemAdi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public DateTime UretimTarihi { get; set; } = DateTime.Now;

        [Range(0, 999999999, ErrorMessage = "Satış fiyatı negatif olamaz.")]
        public decimal SatisFiyati { get; set; }

        [Required(ErrorMessage = "Para birimi zorunludur.")]
        public string ParaBirimi { get; set; } = "TRY";

        public List<SistemParcaGirisi> Parcalar { get; set; } = new();
    }

    public class SistemParcaGirisi
    {
        [Range(1, int.MaxValue)]
        public int ParcaID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Adet 0'dan büyük olmalıdır.")]
        public int Adet { get; set; }
    }
}
