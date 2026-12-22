using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcprojesi1.Models;

namespace mvcprojesi1.Controllers
{
    public class HesapController : Controller
    {
        private readonly ServisDbContext _context;
        private readonly PasswordHasher<Kullanici> _passwordHasher = new();

        public HesapController(ServisDbContext context)
        {
            _context = context;
        }

        public IActionResult Giris(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string email, string sifre, string? returnUrl = null)
        {
            var kullanici = await _context.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k => k.Email == email);

            if (kullanici == null || kullanici.Rol == null || string.IsNullOrEmpty(sifre))
            {
                ViewBag.Hata = "E-posta veya şifre hatalı.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            bool sifreDogruMu = false;

            try
            {
                var sonuc = _passwordHasher.VerifyHashedPassword(kullanici, kullanici.Sifre, sifre);
                if (sonuc == PasswordVerificationResult.Success || sonuc == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    sifreDogruMu = true;
                }
            }
            catch (FormatException)
            {
                // Seed verisinde düz metin şifre (ör. "1234") varsa doğrula ve hash'e çevir
                if (kullanici.Sifre == sifre)
                {
                    sifreDogruMu = true;
                    kullanici.Sifre = _passwordHasher.HashPassword(kullanici, sifre);
                    await _context.SaveChangesAsync();
                }
            }

            if (!sifreDogruMu)
            {
                ViewBag.Hata = "E-posta veya şifre hatalı.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                new Claim(ClaimTypes.Email, kullanici.Email),
                new Claim(ClaimTypes.Role, kullanici.Rol.RolAdi)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "IsEmirleri");
        }

        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var epostaVarMi = await _context.Kullanicilar.AnyAsync(k => k.Email == model.Email);
            if (epostaVarMi)
            {
                ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
                return View(model);
            }

            // Varsayılan rol: Üye (yoksa veritabanında oluştur)
            var uyeRolu = await _context.Roller.FirstOrDefaultAsync(r => r.RolAdi == "Üye");
            if (uyeRolu == null)
            {
                uyeRolu = new Rol { RolAdi = "Üye" };
                _context.Roller.Add(uyeRolu);
                await _context.SaveChangesAsync();
            }

            var yeniKullanici = new Kullanici
            {
                AdSoyad = model.AdSoyad.Trim(),
                Email = model.Email.Trim(),
                RolId = uyeRolu.Id
            };
            yeniKullanici.Sifre = _passwordHasher.HashPassword(yeniKullanici, model.Sifre);

            _context.Kullanicilar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Giris));
        }

        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Giris");
        }

        public IActionResult Yetkisiz()
        {
            return View();
        }
    }
}