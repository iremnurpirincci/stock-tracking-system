using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class Kategori
    {
        public int KategoriID { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)] //Bu alanın uzunluğu en fazla 100 karakter olabilir.
        public string KategoriAdi { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Aciklama { get; set; }

        public List<Parca>? Parcalar { get; set; }
    }
}