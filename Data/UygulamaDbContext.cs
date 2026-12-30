using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }

        //Veritabanında bu varlıklar tablo olarak tutulacak.
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Tedarikci> Tedarikciler { get; set; }
        public DbSet<Parca> Parcalar { get; set; }
        public DbSet<StokHareketleri> StokHareketleri { get; set; }
        public DbSet<Depo> Depolar {get; set;}

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Rol> Roller { get; set; }

        public DbSet<UretilenSistem> UretilenSistemler { get; set; }
        public DbSet<UretilenSistemParca> UretilenSistemParcalar { get; set; }
        public DbSet<UretilenSistemLog> UretilenSistemLoglari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        //ModelBulider nesnesi, Entity Framework Core'un veritabanı şemasını yapılandırmak için kullanıldığı API'yi sağlar.
        //Bu metodu override ederek, varsayılan konvansiyonların ötesinde özel yapılandırmalar yapılabilir.
        {
            base.OnModelCreating(modelBuilder);//Temel DbContext sınıfının OnModelCreating metodunu çağırır. 
            //Bu Entity Framework Core'un varsayılan olarak uyguladığı tüm modelleme konvansiyonların(örneğin, anahtar tanımlamarı, tablo adlandırmaları) korumasını sağlar. 
            //Kendi özel yapılandırmalarımız bu varsayılan üzerine ekleni veya onları geçersiz kılar.

            modelBuilder.Entity<Parca>() //Veritabanındaki Parca tablosunu hedef alır. Bu ifade Parca içic yapılandırma yapmaya başlayacapımızı belirtir.
                .HasIndex(p => p.ParcaKodu) //Parca tablosundaki ParcaKodu sütunu üzerinde bir veritabanı indeksi oluşturulacağını belirtir. İndexler, veritabanı sorgularının performansını artırmak için kullanılır.
                .IsUnique(); //İndexin unique olmasınını sağlar

            modelBuilder.Entity<Kategori>()
                .Property(k => k.KategoriAdi)
                .IsRequired();

            modelBuilder.Entity<Tedarikci>()
                .Property(t => t.FirmaAdi)
                .IsRequired();

            modelBuilder.Entity<Depo>()
                .Property(d => d.DepoAdi)
                .IsRequired();   

            modelBuilder.Entity<Parca>()//Depo-Parca ilişkisi
                .HasOne(p => p.Depo) //Parca varlığının bir Depo varlığı ile tek bir ilişkisi olduğunu belirtir. Bir parça bir depoda olur
                .WithMany(d => d.Parcalar) //Depo birçok parçaya sahip olabilir
                .HasForeignKey(p => p.DepoID)
                .OnDelete(DeleteBehavior.Restrict); //Silinmeye çalışıldığında davranışı kısıtlamk için Restrict kullanılır

            // UretilenSistem → UretilenSistemParca (cascade)
            modelBuilder.Entity<UretilenSistemParca>()
                .HasOne(usp => usp.UretilenSistem)
                .WithMany(us => us.SistemParcalar)
                .HasForeignKey(usp => usp.UretilenSistemID)
                .OnDelete(DeleteBehavior.Cascade);

            // UretilenSistemParca → Parca (restrict — parça silindiğinde sistem kaydı korunur)
            modelBuilder.Entity<UretilenSistemParca>()
                .HasOne(usp => usp.Parca)
                .WithMany()
                .HasForeignKey(usp => usp.ParcaID)
                .OnDelete(DeleteBehavior.Restrict);

            // UretilenSistem → UretilenSistemLog (cascade)
            modelBuilder.Entity<UretilenSistemLog>()
                .HasOne(ul => ul.UretilenSistem)
                .WithMany(us => us.Loglar)
                .HasForeignKey(ul => ul.UretilenSistemID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}