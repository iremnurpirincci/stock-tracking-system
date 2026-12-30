# Stock Tracking System

Parça, depo ve tedarikçi bilgilerini yöneten, stok kritik eşiğin altına düştüğünde e-posta gönderen ASP.NET Core MVC uygulaması. Üretilen sistemlerin parça maliyetini kaydeder ve kâr analizi sunar. 2026 yılındaki zorunlu staj sırasında geliştirildi.

## Özellikler

- Parça, kategori, tedarikçi ve depo yönetimi
- Stok giriş, çıkış, iade, fire ve sayım düzeltme hareketleri; yetersiz stokta çıkışın engellenmesi
- Kritik eşik uyarısı: e-posta bildirimi, tekrar gönderimi önleyen durum takibi
- Olağandışı çıkış uyarısı (miktar kritik eşiğin en az 3 katıysa)
- Üretilen sistemler: kullanılan parçaları stoktan düşer, birim maliyeti üretim anındaki fiyatla saklar
- Kâr analizi: maliyet, kâr marjı ve mark-up; Excel ve PDF çıktısı
- Admin ve Kullanıcı rolleri, cookie tabanlı oturum, hash'lenmiş şifreler

## Teknolojiler

- C#, ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10, Microsoft SQL Server
- Bootstrap, jQuery
- ClosedXML (Excel), QuestPDF (PDF)

## Proje yapısı

```
Controllers/    HTTP istekleri ve iş kuralları
Models/         Veritabanı varlıkları
ViewModels/     Ekranlara özel veri modelleri
Views/          Razor sayfaları
Services/       E-posta bildirimi
Data/           Entity Framework DbContext
Migrations/     Veritabanı şema geçmişi
wwwroot/        CSS, JavaScript ve kütüphaneler
```

## Kurulum

Gerekenler: .NET 10 SDK ve Docker (veya kendi SQL Server'ınız).

1. Veritabanını başlatın:

   ```bash
   cp .env.example .env          # MSSQL_SA_PASSWORD değerini doldurun
   docker compose up -d
   ```

2. Gizli ayarları .NET user-secrets ile tanımlayın. Bu değerler repoya girmez:

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1434;Database=StokTakipSistemiDb;User Id=sa;Password=SA_SIFRESI;TrustServerCertificate=True"
   dotnet user-secrets set "IlkKurulum:AdminSifre" "ADMIN_SIFRESI"
   dotnet user-secrets set "IlkKurulum:KullaniciSifre" "KULLANICI_SIFRESI"
   ```

3. Uygulamayı çalıştırın:

   ```bash
   dotnet run
   ```

İlk açılışta tablolar oluşturulur ve `admin` ile `kullanici` hesapları belirlediğiniz şifrelerle eklenir.

E-posta uyarısı isteğe bağlıdır. Açmak için `EmailAyarlari:GondericiEmail`, `EmailAyarlari:GondericiSifre` ve `EmailAyarlari:YoneticiEmail` değerlerini aynı yöntemle tanımlayın.

## Bilinen sınırlar

- İş kuralları controller sınıflarındadır, ayrı bir servis katmanı yoktur.
- Otomatik test bulunmaz.

## Lisans

[MIT](LICENSE)
