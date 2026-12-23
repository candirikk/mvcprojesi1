using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvcprojesi1.Models;

namespace mvcprojesi1.Controllers
{
    [Authorize]
    public class IsEmirleriController : Controller
    {
        private readonly ServisDbContext _context;
        private readonly IWebHostEnvironment _env;

        public IsEmirleriController(ServisDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private string? AktifKullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        private bool YoneticiMi => User.IsInRole("Yönetici");

        // GET: IsEmirleri
        public async Task<IActionResult> Index(
            string? arama,
            int? kategoriId,
            int? durumId,
            decimal? minTutar,
            decimal? maxTutar,
            string? siralama)
        {
            var sorgu = _context.IsEmirleri
                .Include(i => i.ServisKategorisi)
                .Include(i => i.ServisDurumu)
                .Where(i => !i.IsDeleted)
                .AsQueryable();

            if (!YoneticiMi)
            {
                sorgu = sorgu.Where(i => i.KullaniciId == AktifKullaniciId);
            }

            if (!string.IsNullOrWhiteSpace(arama))
            {
                arama = arama.Trim();
                sorgu = sorgu.Where(i =>
                    i.Plaka.Contains(arama) ||
                    i.AracModeli.Contains(arama) ||
                    (i.TalepAciklamasi != null && i.TalepAciklamasi.Contains(arama)) ||
                    (i.IslemAciklamasi != null && i.IslemAciklamasi.Contains(arama)));
            }

            if (kategoriId.HasValue)
                sorgu = sorgu.Where(i => i.ServisKategorisiId == kategoriId.Value);

            if (durumId.HasValue)
                sorgu = sorgu.Where(i => i.ServisDurumuId == durumId.Value);

            if (minTutar.HasValue)
                sorgu = sorgu.Where(i => i.ToplamTutar >= minTutar.Value);

            if (maxTutar.HasValue)
                sorgu = sorgu.Where(i => i.ToplamTutar <= maxTutar.Value);

            sorgu = siralama switch
            {
                "tutar_asc" => sorgu.OrderBy(i => i.ToplamTutar),
                "tutar_desc" => sorgu.OrderByDescending(i => i.ToplamTutar),
                "plaka" => sorgu.OrderBy(i => i.Plaka),
                _ => sorgu.OrderByDescending(i => i.Id)
            };

            ViewBag.Kategoriler = await KategoriSelectListAsync(kategoriId);
            ViewBag.Durumlar = await DurumSelectListAsync(durumId);
            ViewBag.Arama = arama;
            ViewBag.KategoriId = kategoriId;
            ViewBag.DurumId = durumId;
            ViewBag.MinTutar = minTutar;
            ViewBag.MaxTutar = maxTutar;
            ViewBag.Siralama = siralama;

            return View(await sorgu.ToListAsync());
        }

        // GET: IsEmirleri/CopKutusu
        [Authorize(Roles = "Yönetici")]
        public async Task<IActionResult> CopKutusu()
        {
            var silinenler = await _context.IsEmirleri
                .Include(i => i.ServisKategorisi)
                .Include(i => i.ServisDurumu)
                .Where(i => i.IsDeleted)
                .OrderByDescending(i => i.DeletedAt ?? DateTime.MinValue)
                .ThenByDescending(i => i.Id)
                .ToListAsync();

            return View(silinenler);
        }

        // POST: IsEmirleri/GeriYukle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Yönetici")]
        public async Task<IActionResult> GeriYukle(int id)
        {
            var isEmri = await _context.IsEmirleri.FirstOrDefaultAsync(i => i.Id == id);
            if (isEmri == null) return NotFound();

            isEmri.IsDeleted = false;
            isEmri.DeletedAt = null;
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{isEmri.Plaka} plakalı iş emri geri yüklendi.";
            return RedirectToAction(nameof(CopKutusu));
        }

        // GET: IsEmirleri/ExcelRapor
        public async Task<IActionResult> ExcelRapor()
        {
            var sorgu = _context.IsEmirleri
                .Include(i => i.ServisKategorisi)
                .Include(i => i.ServisDurumu)
                .Where(i => !i.IsDeleted)
                .AsQueryable();

            if (!YoneticiMi)
            {
                if (string.IsNullOrEmpty(AktifKullaniciId))
                    return Forbid();

                sorgu = sorgu.Where(i => i.KullaniciId == AktifKullaniciId);
            }

            var kayitlar = await sorgu
                .OrderByDescending(i => i.Id)
                .ToListAsync();

            static string Csv(string? s) => $"\"{(s ?? "").Replace("\"", "\"\"").Replace(";", ",")}\"";

            var sb = new StringBuilder();

            sb.AppendLine("GENEL OZET");
            sb.AppendLine("Metrik;Deger");
            sb.AppendLine($"Toplam Is Emri;{kayitlar.Count}");
            sb.AppendLine($"Dekontlu Kayit Sayisi;{kayitlar.Count(x => !string.IsNullOrWhiteSpace(x.DekontYolu))}");
            sb.AppendLine($"Toplam Parca Tutari;{kayitlar.Sum(x => x.ParcaTutari):0.00}");
            sb.AppendLine($"Toplam Iscilik Tutari;{kayitlar.Sum(x => x.IscilikTutari):0.00}");
            sb.AppendLine($"Genel Toplam Tutar;{kayitlar.Sum(x => x.ToplamTutar):0.00}");
            sb.AppendLine();

            sb.AppendLine("KATEGORI BAZLI OZET");
            sb.AppendLine("Kategori;Kayit Sayisi;Toplam Parca;Toplam Iscilik;Genel Toplam");
            foreach (var g in kayitlar
                .GroupBy(x => x.ServisKategorisi?.KategoriAdi ?? "Belirtilmedi")
                .OrderByDescending(g => g.Sum(x => x.ToplamTutar)))
            {
                sb.AppendLine($"{Csv(g.Key)};{g.Count()};{g.Sum(x => x.ParcaTutari):0.00};{g.Sum(x => x.IscilikTutari):0.00};{g.Sum(x => x.ToplamTutar):0.00}");
            }
            sb.AppendLine();

            sb.AppendLine("IS EMRI DETAYLARI");
            sb.AppendLine("Id;Plaka;Arac Modeli;Kategori;Durum;Talep Aciklamasi;Yapilan Islem;Parca Tutari;Iscilik Tutari;Toplam Tutar;Dekont");
            foreach (var item in kayitlar)
            {
                var kategori = item.ServisKategorisi?.KategoriAdi ?? "-";
                var durum = item.ServisDurumu?.DurumAdi ?? item.Durum ?? "-";
                var dekont = string.IsNullOrWhiteSpace(item.DekontYolu) ? "Yok" : "Var";
                sb.AppendLine($"{item.Id};{Csv(item.Plaka)};{Csv(item.AracModeli)};{Csv(kategori)};{Csv(durum)};{Csv(item.TalepAciklamasi)};{Csv(item.IslemAciklamasi)};{item.ParcaTutari:0.00};{item.IscilikTutari:0.00};{item.ToplamTutar:0.00};{dekont}");
            }

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            var dosyaAdi = YoneticiMi
                ? $"servis_raporu_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                : $"arac_gecmisim_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            return File(bytes, "text/csv; charset=utf-8", dosyaAdi);
        }

        // GET: IsEmirleri/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var isEmri = await _context.IsEmirleri
                .Include(i => i.ServisKategorisi)
                .Include(i => i.ServisDurumu)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (isEmri == null) return NotFound();
            if (!YoneticiMi && isEmri.KullaniciId != AktifKullaniciId) return Forbid();

            return View(isEmri);
        }

        // GET: IsEmirleri/Create
        public async Task<IActionResult> Create()
        {
            if (YoneticiMi) return Forbid();
            await DropdownlariYukleAsync();
            return View(new IsEmri());
        }

        // POST: IsEmirleri/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IsEmri isEmri)
        {
            if (YoneticiMi) return Forbid();

            isEmri.KullaniciId = AktifKullaniciId;
            isEmri.IslemAciklamasi = null;
            isEmri.IsDeleted = false;
            isEmri.DeletedAt = null;
            isEmri.ParcaTutari = 0;
            isEmri.IscilikTutari = 0;
            isEmri.ToplamTutar = 0;

            var varsayilanKategoriId = await _context.ServisKategorileri
                .OrderBy(k => k.Id).Select(k => (int?)k.Id).FirstOrDefaultAsync();
            if (varsayilanKategoriId.HasValue)
            {
                isEmri.ServisKategorisiId = varsayilanKategoriId.Value;
                ModelState.Remove(nameof(IsEmri.ServisKategorisiId));
            }

            var beklemedeDurum = await _context.ServisDurumlari
                .FirstOrDefaultAsync(d => d.DurumAdi.Contains("Bekle"));
            if (beklemedeDurum != null)
            {
                isEmri.ServisDurumuId = beklemedeDurum.Id;
                isEmri.Durum = beklemedeDurum.DurumAdi;
                ModelState.Remove(nameof(IsEmri.ServisDurumuId));
            }

            ModelState.Remove(nameof(IsEmri.ToplamTutar));
            ModelState.Remove(nameof(IsEmri.KullaniciId));

            if (ModelState.IsValid)
            {
                _context.Add(isEmri);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await DropdownlariYukleAsync(isEmri.ServisKategorisiId, isEmri.ServisDurumuId);
            return View(isEmri);
        }

        // GET: IsEmirleri/Edit/5
        [Authorize(Roles = "Yönetici")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var isEmri = await _context.IsEmirleri.FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted);
            if (isEmri == null) return NotFound();

            await DropdownlariYukleAsync(isEmri.ServisKategorisiId, isEmri.ServisDurumuId);
            return View(isEmri);
        }

        // POST: IsEmirleri/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Yönetici")]
        public async Task<IActionResult> Edit(int id, IsEmri isEmri)
        {
            if (id != isEmri.Id) return NotFound();

            var mevcut = await _context.IsEmirleri.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (mevcut == null) return NotFound();

            isEmri.KullaniciId = mevcut.KullaniciId;
            isEmri.TalepAciklamasi = mevcut.TalepAciklamasi;
            isEmri.DekontYolu = mevcut.DekontYolu;
            isEmri.IsDeleted = false;
            isEmri.DeletedAt = null;
            isEmri.ToplamTutar = isEmri.ParcaTutari + isEmri.IscilikTutari;

            var durumKaydi = await _context.ServisDurumlari.FindAsync(isEmri.ServisDurumuId);
            if (durumKaydi != null) isEmri.Durum = durumKaydi.DurumAdi;

            ModelState.Remove(nameof(IsEmri.ToplamTutar));
            ModelState.Remove(nameof(IsEmri.KullaniciId));
            ModelState.Remove(nameof(IsEmri.TalepAciklamasi));
            ModelState.Remove(nameof(IsEmri.DekontYolu));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(isEmri);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.IsEmirleri.AnyAsync(e => e.Id == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await DropdownlariYukleAsync(isEmri.ServisKategorisiId, isEmri.ServisDurumuId);
            return View(isEmri);
        }

        // POST: IsEmirleri/DekontYukle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DekontYukle(int id, IFormFile? dekontDosyasi)
        {
            var isEmri = await _context.IsEmirleri
                .Include(i => i.ServisDurumu)
                .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted);

            if (isEmri == null) return NotFound();
            if (!YoneticiMi && isEmri.KullaniciId != AktifKullaniciId) return Forbid();

            var durumAdi = (isEmri.ServisDurumu?.DurumAdi ?? isEmri.Durum ?? "").ToLowerInvariant();
            if (!(durumAdi.Contains("tamam") || durumAdi.Contains("bit")))
            {
                TempData["Hata"] = "Dekont yalnızca tamamlanmış iş emirleri için yüklenebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (dekontDosyasi == null || dekontDosyasi.Length == 0)
            {
                TempData["Hata"] = "Lütfen geçerli bir dekont dosyası seçin.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var uzanti = Path.GetExtension(dekontDosyasi.FileName).ToLowerInvariant();
            if (!new[] { ".pdf", ".jpg", ".jpeg", ".png" }.Contains(uzanti))
            {
                TempData["Hata"] = "Sadece PDF, JPG veya PNG dosyaları yüklenebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var klasorYolu = Path.Combine(_env.WebRootPath, "dekontlar");
            Directory.CreateDirectory(klasorYolu);
            var dosyaAdi = $"dekont_{id}_{Guid.NewGuid():N}{uzanti}";
            var tamYol = Path.Combine(klasorYolu, dosyaAdi);

            await using var stream = new FileStream(tamYol, FileMode.Create);
            await dekontDosyasi.CopyToAsync(stream);

            isEmri.DekontYolu = $"/dekontlar/{dosyaAdi}";
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Dekont başarıyla yüklendi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: IsEmirleri/Delete/5
        [Authorize(Roles = "Yönetici")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var isEmri = await _context.IsEmirleri
                .Include(i => i.ServisKategorisi)
                .Include(i => i.ServisDurumu)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (isEmri == null) return NotFound();
            return View(isEmri);
        }

        // POST: IsEmirleri/Delete/5 (Soft Delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Yönetici")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var isEmri = await _context.IsEmirleri.FirstOrDefaultAsync(i => i.Id == id);
            if (isEmri != null && !isEmri.IsDeleted)
            {
                isEmri.IsDeleted = true;
                isEmri.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{isEmri.Plaka} plakalı iş emri çöp kutusuna taşındı.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> KategoriSelectListAsync(int? seciliId = null)
        {
            var kategoriler = await _context.ServisKategorileri.OrderBy(k => k.Id).ToListAsync();
            return kategoriler.Select(k => new SelectListItem
            {
                Value = k.Id.ToString(),
                Text = k.KategoriAdi,
                Selected = seciliId.HasValue && k.Id == seciliId.Value
            }).ToList();
        }

        private async Task<List<SelectListItem>> DurumSelectListAsync(int? seciliId = null)
        {
            var durumlar = await _context.ServisDurumlari.OrderBy(d => d.Id).ToListAsync();
            return durumlar.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.DurumAdi,
                Selected = seciliId.HasValue && d.Id == seciliId.Value
            }).ToList();
        }

        private async Task DropdownlariYukleAsync(int? seciliKategoriId = null, int? seciliDurumId = null)
        {
            ViewBag.ServisKategorisiId = await KategoriSelectListAsync(seciliKategoriId);
            ViewBag.ServisDurumuId = await DurumSelectListAsync(seciliDurumId);
        }
    }
}