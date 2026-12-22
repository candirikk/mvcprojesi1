using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcprojesi1.Models;

namespace mvcprojesi1.Controllers
{
    [Authorize(Roles = "Yönetici")]
    public class RolYonetimiController : Controller
    {
        private readonly ServisDbContext _context;

        public RolYonetimiController(ServisDbContext context)
        {
            _context = context;
        }

        public record KullaniciSatiri(
            string Id,
            string Ad,
            string Rol,
            bool KendiHesabi
        );

        // GET: RolYonetimi
        public async Task<IActionResult> Index()
        {
            var aktifKullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var aktifKullaniciAdi = User.Identity?.Name ?? "";

            var kullaniciSet = _context.Set<Kullanici>();
            var liste = await kullaniciSet.AsNoTracking().ToListAsync();

            var satirlar = liste.Select(u =>
            {
                var idProp = u.GetType().GetProperty("Id")?.GetValue(u)?.ToString() ?? "";
                var emailProp = u.GetType().GetProperty("Email")?.GetValue(u)?.ToString();
                var userNameProp = u.GetType().GetProperty("UserName")?.GetValue(u)?.ToString();
                var rolProp = u.GetType().GetProperty("Rol")?.GetValue(u)?.ToString() ?? "Üye";

                var ad = !string.IsNullOrWhiteSpace(emailProp)
                    ? emailProp
                    : (!string.IsNullOrWhiteSpace(userNameProp) ? userNameProp : idProp);

                var kendiMi = (!string.IsNullOrWhiteSpace(aktifKullaniciId) && idProp == aktifKullaniciId)
                              || (!string.IsNullOrWhiteSpace(aktifKullaniciAdi) && ad == aktifKullaniciAdi);

                return new KullaniciSatiri(idProp, ad, rolProp, kendiMi);
            })
            .OrderBy(x => x.Ad)
            .ToList();

            return View(satirlar);
        }

        // POST: RolYonetimi/RolGuncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolGuncelle(string userId, string rolAdi)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(rolAdi))
            {
                TempData["Hata"] = "Kullanıcı veya rol bilgisi eksik.";
                return RedirectToAction(nameof(Index));
            }

            var aktifKullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var aktifKullaniciAdi = User.Identity?.Name ?? "";

            var kullaniciSet = _context.Set<Kullanici>();
            var liste = await kullaniciSet.ToListAsync();

            object? hedef = null;
            string hedefId = "";
            string hedefAd = "";
            string hedefRol = "";
            int yoneticiSayisi = 0;

            foreach (var u in liste)
            {
                var idVal = u.GetType().GetProperty("Id")?.GetValue(u)?.ToString() ?? "";
                var emailVal = u.GetType().GetProperty("Email")?.GetValue(u)?.ToString();
                var userNameVal = u.GetType().GetProperty("UserName")?.GetValue(u)?.ToString();
                var adVal = !string.IsNullOrWhiteSpace(emailVal) ? emailVal : (userNameVal ?? idVal);
                var rolVal = u.GetType().GetProperty("Rol")?.GetValue(u)?.ToString() ?? "";

                if (rolVal == "Yönetici") yoneticiSayisi++;

                if (idVal == userId)
                {
                    hedef = u;
                    hedefId = idVal;
                    hedefAd = adVal;
                    hedefRol = rolVal;
                }
            }

            if (hedef == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var kendiMi = (!string.IsNullOrWhiteSpace(aktifKullaniciId) && hedefId == aktifKullaniciId)
                          || (!string.IsNullOrWhiteSpace(aktifKullaniciAdi) && hedefAd == aktifKullaniciAdi);

            if (kendiMi && rolAdi != "Yönetici")
            {
                TempData["Hata"] = "Kendi yönetici rolünüzü kaldıramazsınız.";
                return RedirectToAction(nameof(Index));
            }

            if (hedefRol == "Yönetici" && rolAdi != "Yönetici" && yoneticiSayisi <= 1)
            {
                TempData["Hata"] = "Sistemde en az bir yönetici kalmalıdır.";
                return RedirectToAction(nameof(Index));
            }

            var rolPropInfo = hedef.GetType().GetProperty("Rol");
            if (rolPropInfo != null && rolPropInfo.CanWrite)
            {
                rolPropInfo.SetValue(hedef, rolAdi);
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{hedefAd} kullanıcısının rolü güncellendi.";
            }
            else
            {
                TempData["Hata"] = "Kullanıcı modelinde 'Rol' alanı bulunamadı.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: RolYonetimi/KullaniciSil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KullaniciSil(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                TempData["Hata"] = "Geçersiz kullanıcı.";
                return RedirectToAction(nameof(Index));
            }

            var aktifKullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var aktifKullaniciAdi = User.Identity?.Name ?? "";

            var kullaniciSet = _context.Set<Kullanici>();
            var liste = await kullaniciSet.ToListAsync();

            object? hedef = null;
            string hedefId = "";
            string hedefAd = "";
            string hedefRol = "";
            int yoneticiSayisi = 0;

            foreach (var u in liste)
            {
                var idVal = u.GetType().GetProperty("Id")?.GetValue(u)?.ToString() ?? "";
                var emailVal = u.GetType().GetProperty("Email")?.GetValue(u)?.ToString();
                var userNameVal = u.GetType().GetProperty("UserName")?.GetValue(u)?.ToString();
                var adVal = !string.IsNullOrWhiteSpace(emailVal) ? emailVal : (userNameVal ?? idVal);
                var rolVal = u.GetType().GetProperty("Rol")?.GetValue(u)?.ToString() ?? "";

                if (rolVal == "Yönetici") yoneticiSayisi++;

                if (idVal == userId)
                {
                    hedef = u;
                    hedefId = idVal;
                    hedefAd = adVal;
                    hedefRol = rolVal;
                }
            }

            if (hedef == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var kendiMi = (!string.IsNullOrWhiteSpace(aktifKullaniciId) && hedefId == aktifKullaniciId)
                          || (!string.IsNullOrWhiteSpace(aktifKullaniciAdi) && hedefAd == aktifKullaniciAdi);

            if (kendiMi)
            {
                TempData["Hata"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            if (hedefRol == "Yönetici" && yoneticiSayisi <= 1)
            {
                TempData["Hata"] = "Son yönetici hesabı silinemez.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Remove(hedef);
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{hedefAd} kullanıcısı silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Kullanıcıya bağlı kayıtlar bulunduğu için silinemedi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}