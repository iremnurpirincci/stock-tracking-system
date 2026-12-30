using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StokTakipSistemi.Models
{
    public class Kullanici
    {
        [Key]
        public int KullaniciId { get; set; }

        [Required]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required]
        public string SifreHash { get; set; } = string.Empty;

        public bool AktifMi { get; set; } = true;

        public int RolId { get; set; }

        [ForeignKey("RolId")]
        public Rol? Rol { get; set; }
    }
}