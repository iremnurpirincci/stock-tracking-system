using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace StokTakipSistemi.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly UygulamaDbContext _context;

        public AuthController(UygulamaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = await _context.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k =>
                    k.KullaniciAdi == model.KullaniciAdi &&
                    k.AktifMi == true);

            if (kullanici == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            var passwordHasher = new PasswordHasher<object>();
            var sonuc = passwordHasher.VerifyHashedPassword(
                new object(),
                kullanici.SifreHash,
                model.Sifre
            );

            if (sonuc == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
                new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                new Claim("KullaniciAdi", kullanici.KullaniciAdi),
                new Claim(ClaimTypes.Role, kullanici.Rol?.RolAdi ?? "Kullanici")
            };

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CookieAuth", principal, new AuthenticationProperties
            {
                IsPersistent = model.BeniHatirla,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(60)
            });

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}