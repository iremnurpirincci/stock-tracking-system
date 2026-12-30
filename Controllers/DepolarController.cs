using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc; //Controller tanımlamak, HTTP yanıtları, Routing için kullanılır. Web sayfalarını görmek, yönlendirme yapmak için
using Microsoft.EntityFrameworkCore; //Veritabanı işlemleri için kullanılır(kaydet,sil,listele). 
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers
{
    [Authorize]
    public class DepolarController : Controller 
    {
        private readonly UygulamaDbContext _context; //readonly = sadece constructor içinde bir kez atanabilir, sonradan değiştirilemez
        //_context => _ ile başlaması bunun bir sınıf değişkeni olduğunu belirtmek için
        //_context veritabanına açılan kapı
        //readonly kapı bir kez kurulur sonra değiştirilemez

        public DepolarController(UygulamaDbContext context)
        {
            _context = context;
        }// Burası constuctor 
        /*Constructor(yapıcı metod) nesne yönelimli programlamada(OOP) bir sınıftan(class) yeni bir nesne(instance) oluşturulduğunda otomatik çalışan özel bir fonksiyon
        Sınıfın başlangıç durumunu ayarlar, değişkenleri başlatır ve nesneyi kullanmaya hazır hale getirir. Genelde sınıfla aynı isimde ve her nesne oluşumunda bir kez çalışır.
        Geri dönüş tipi yok (void dahil)*/
        //Sınıf ilk oluşturulduğunda otomatik çalışır. Kullanıcı Depolar adresine gittiğinde ASP.NET bu controller'ı oluşturur ve bu metot çalışır.
        //AppDbContext context parametresi ile ASP.NET tarafından otomatik doldurulur. Buna Dependency Injection denir. 
        //AppDbContext() diye elle oluşturmak zorunda kalmayız sistem hazır verir. 
        

       public async Task<IActionResult> Index()
        {

            var depolar = await _context.Depolar
                .OrderBy(d => d.DepoAdi)
                .ToListAsync();
            return View(depolar);
        }

        //async => Bu metod asenkron çalışır. Normalde veritabanından cevap beklerken program bloke olur, başka iş yapamaz.
        //async ile program beklerken diğer işlere devam eder, cevap gelince buraya döner. Performans için kritik.
        /* Task<IActionResult> ->ise "bir HTTP cevabı döneceğim demek (View, Redirect, 404 hepsi birer IActiıonResult)
        _context.Depolar => Depolar tablosuna git.
        .ToListAsync() => HEpsini liste olarak getir(asenkron)
        return View(...) => Bu listeyi HTML sayfasına gönder, göster
        */
        /*
        async/await olmadan veritabnı cevap verene kadar program donar, kimse siteyi kullanamaz.
        async ile program beklerken başkalarına hizmet vermeye devam eder.
        */
        

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var depo = await _context.Depolar
                .FirstOrDefaultAsync( d => d.DepoID == id); //DepoId'si bu sayıya eşit olan ilk kaydı bul, yoksa null döndür  
                // "m => " kısmı bir lambda ifadesidir. Yani her kayıt için şu koşula bak demek

            if (depo == null) return NotFound(); // Veritabanında o ID'li depo yoksa yine 404

            return View(depo);
        }


        //Create Get
        public IActionResult Create(){
            return View();
        }//Kullanıcı Yeni Depo Ekle butonuna tıkladığında sadece boş formu gösterir.
        //Veritabanıyla henüz işi yok, bu yüzden async bile kullanmaya gerek yok

        //CREATE Post
        [HttpPost] //Sadece form gönderildiğinde (POST isteği) çalışır
        [ValidateAntiForgeryToken] //GÜvenlik kalkanı. Başka sitelerden sahte form gönderimini engeller.
        public async Task<IActionResult> Create(Depo depo)
        {
            if (ModelState.IsValid) //Kullanıcının girdiği veriler kurallara uygun mu diye kontrol eder  Zorunlu alanı boş bıraktıysa false döner.
            {
                _context.Add(depo); //Yeni depoyu bellekte ekle  
                await _context.SaveChangesAsync();
                TempData["BasariMesaji"]="Depo başarıyla eklendi.";
                return RedirectToAction(nameof(Index)); //listeye geri yönlendirir
            }
            return View(depo); //veriler hatalıysa formu hata mesajlarıyla tekrar göster
        }
        /*
        Kullanıcı formu doldurup kaydet'e bastığında bu çalışır  

        */


        //Edit Get
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var depo = await _context.Depolar.FindAsync(id); //FindAsync(id)-> Primary key ile arama yapar. FirstOrDefaultAsync'ten hızlıdır çünkü direkt ID'ye göre gider.
            if(depo == null) return NotFound();

            return View(depo);
        }//Düzenle butonuna tıklandığında var olan deponun bilgilerini forma doldurarak gösterir

        //Edit Post 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Depo depo)
        {
            if (id != depo.DepoID) return NotFound(); //URL'deki ID ile formdan gelen ID uyuşmuyor mu

            if (ModelState.IsValid){
                try
                {
                    _context.Depolar.Update(depo);
                    await _context.SaveChangesAsync();

                    TempData["BAsariMesaji"] = "Depo başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepoExist(depo.DepoID))
                        return NotFound();
                    else
                        throw;

                }
            }
            return View(depo);
        }


        //Delete Get
        public async Task<IActionResult> Delete(int? id){
            if (id == null) return NotFound();

            var depo = await _context.Depolar.FirstOrDefaultAsync(d => d.DepoID == id);

            if (depo == null) return NotFound();

            return View(depo);
        } // Bu depoyu silmek istediğinize emin misiniz? sayfasını gösterir. Sadece onay ister,silmez.


        //DELETE POST
        [HttpPost, ActionName("Delete")] //ActionName("Delete") -> Bu metdoun adı DeleteConfirmed ama dışarıya Delete gibi davranır. Neden? Çünkü hem GET hem POST için aynı isimde iki motot olamaz
        // Bu yüzden metodu farklı adlandırıp ActionName ile URL ismini eşleştiririz
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var depo = await _context.Depolar.FindAsync(id);

            if (depo != null)
            {
                bool depoyaBagliParcaVarMi = await _context.Parcalar
                    .AnyAsync(p => p.DepoID == id);

                if(depoyaBagliParcaVarMi){
                    TempData["HataMesaji"] = "Bu depoya bağlı parçalar olduğu için depo silinemez.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Depolar.Remove(depo);
                await _context.SaveChangesAsync();

                TempData["BasariMesaji"]="Depo başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
        //Kullanıcı Evet, sil. dediğinde çalışır.

        private bool DepoExist(int id){
            return _context.Depolar.Any(d => d.DepoID == id);
        }

    }
}

/* Genel Akış Özeti
Kullanıcı URL'ye gider -> ASP.NET Controller'ı oluşturur(Contructor çalışır.) -> İlgili metot çalışır
-> Veritabanı işlemi yapılır (_context üzerinden) -> View'e veri gönderlilir -> HTML sayfası oluşur. ->Kullanıcı görür.*/