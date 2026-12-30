using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class Rol
    {
        [Key]
        public int RolId { get; set; }

        [Required]
        [StringLength(50)]
        public string RolAdi { get; set; } = string.Empty;

        public ICollection<Kullanici>? Kullanicilar {get; set; }
    }
}