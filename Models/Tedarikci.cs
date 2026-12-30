using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class Tedarikci
    {
        public int TedarikciID { get; set; }

        [Required(ErrorMessage = "Firma adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Firma adı en fazla 150 karakter olabilir.")]
        public string FirmaAdi { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Yetkili adı en fazla 100 karakter olabilir.")]
        public string? YetkiliAdi { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string? Telefon { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string? Email { get; set; }

        [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
        public string? Adres { get; set; }

        [StringLength(50, ErrorMessage = "Vergi no en fazla 50 karakter olabilir.")]
        public string? VergiNo { get; set; }

        public bool AktifMi { get; set; } = true;

        public List<Parca>? Parcalar { get; set; }
    }
}