using Microsoft.AspNetCore.Mvc.Rendering;

namespace mvcprojesi1.Models
{
    public class KullaniciSatirViewModel
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MevcutRolAdi { get; set; } = string.Empty;
        public int SeciliRolId { get; set; }
        public List<SelectListItem> Roller { get; set; } = new();
    }

    public class KullaniciRolYonetimiViewModel
    {
        public List<KullaniciSatirViewModel> Kullanicilar { get; set; } = new();
        public string? Mesaj { get; set; }
        public string? HataMesaji { get; set; }
    }
}