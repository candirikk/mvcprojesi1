using mvcprojesi1.Models;

namespace mvcprojesi1.Models
{
    public class DashboardViewModel
    {
        public int ToplamIsEmri { get; set; }
        public int AktifKategoriSayisi { get; set; }
        public int DurumSayisi { get; set; }
        public int KayitliKullaniciSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
        public List<IsEmri> SonIsEmirleri { get; set; } = new();
    }
}