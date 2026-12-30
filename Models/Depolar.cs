/*Bu namespace, model sınıflarındaki özelliklere (property) doğrulama (validation) kuralları 
ve görüntüleme (display) meta verileri eklemek için kullanılan öznitelikleri (attributes) içerir. Veri ekleme,
güncelleme gibi işlemlerde kullanıcıdan alınan verilerin belirli kurallara uygun olup olmadığını kontrol etmek
için kullanılır. Bu sayede, veritabanına yanlış veya eksik veri girişi engellenir ve kullanıcıya anlamlı geri bildirimler sunulur.*/
using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class Depo
    {
        public int DepoID {get; set;}

        [Required(ErrorMessage ="Depo adı zorunludur.")]
        [StringLength(100)]
        public string? DepoAdi {get; set;} =string.Empty; //Null olamaz varsayıalan değer atanmış.

        [StringLength(100)]
        public string? SorumluKisi {get; set;}


        [Phone(ErrorMessage ="Geçersiz Numara")]
        public string? Telefon {get; set;} // ?  nullable => null (ya da string) olabilir.

        [StringLength(250)]
        public string? Adres {get; set;}

        public bool AktifMi {get; set;}

        public List<Parca>? Parcalar {get; set;}
         
    }
}