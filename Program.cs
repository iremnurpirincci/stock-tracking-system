using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;
using StokTakipSistemi.Services;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

// Migrations otomatik uygulanır ve ilk admin kullanıcı oluşturulur
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UygulamaDbContext>();
    db.Database.Migrate();

    if (!db.Roller.Any())
    {
        db.Roller.AddRange(
            new Rol { RolAdi = "Admin" },
            new Rol { RolAdi = "Kullanici" }
        );
        db.SaveChanges();
    }

    if (!db.Kullanicilar.Any())
    {
        // İlk şifreler koda yazılmaz; user-secrets veya ortam değişkeninden okunur (README'ye bakın)
        var adminSifre = app.Configuration["IlkKurulum:AdminSifre"];
        var kullaniciSifre = app.Configuration["IlkKurulum:KullaniciSifre"];
        if (string.IsNullOrWhiteSpace(adminSifre) || string.IsNullOrWhiteSpace(kullaniciSifre))
            throw new InvalidOperationException("İlk kurulum için IlkKurulum:AdminSifre ve IlkKurulum:KullaniciSifre tanımlanmalı.");

        var hasher = new PasswordHasher<object>();
        var adminRol = db.Roller.First(r => r.RolAdi == "Admin");
        var kullaniciRol = db.Roller.First(r => r.RolAdi == "Kullanici");

        db.Kullanicilar.AddRange(
            new Kullanici
            {
                AdSoyad = "Sistem Yöneticisi",
                KullaniciAdi = "admin",
                SifreHash = hasher.HashPassword(new object(), adminSifre),
                AktifMi = true,
                RolId = adminRol.RolId
            },
            new Kullanici
            {
                AdSoyad = "Standart Kullanıcı",
                KullaniciAdi = "kullanici",
                SifreHash = hasher.HashPassword(new object(), kullaniciSifre),
                AktifMi = true,
                RolId = kullaniciRol.RolId
            }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
