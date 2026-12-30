using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class UretilenSistemLog
    {
        [Key]
        public int LogID { get; set; }

        public int UretilenSistemID { get; set; }
        public UretilenSistem? UretilenSistem { get; set; }

        [Required]
        [StringLength(100)]
        public string Aksiyon { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string KullaniciAdi { get; set; } = string.Empty;
    }
}
