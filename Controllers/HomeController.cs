using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcprojesi1.Models;

namespace mvcprojesi1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ServisDbContext _context;

        public HomeController(ServisDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sonIsEmirleri = await _context.IsEmirleri
                .Include(i => i.ServisKategorisi)
                .Include(i => i.ServisDurumu)
                .OrderByDescending(i => i.Id)
                .Take(5)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                ToplamIsEmri = await _context.IsEmirleri.CountAsync(),
                AktifKategoriSayisi = await _context.ServisKategorileri.CountAsync(),
                DurumSayisi = await _context.ServisDurumlari.CountAsync(),
                KayitliKullaniciSayisi = await _context.Kullanicilar.CountAsync(),
                ToplamCiro = await _context.IsEmirleri.SumAsync(i => (decimal?)i.ToplamTutar) ?? 0m,
                SonIsEmirleri = sonIsEmirleri
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}