using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StokTakipSistemi.Models
{
    public class UretilenSistemParca
    {
        public int Id { get; set; }

        public int UretilenSistemID { get; set; }
        public UretilenSistem? UretilenSistem { get; set; }

        [Required]
        public int ParcaID { get; set; }
        public Parca? Parca { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Adet 0'dan büyük olmalıdır.")]
        public int Adet { get; set; }

        // Üretim anındaki birim maliyet snapshot'ı — güncel BirimFiyat değişse de bu değer korunur
        [Column(TypeName = "decimal(18,2)")]
        public decimal BirimMaliyet { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SatirToplami { get; set; }
    }
}
