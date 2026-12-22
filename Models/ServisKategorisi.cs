namespace mvcprojesi1.Models
{
    public class ServisKategorisi
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public bool AktifMi { get; set; } = true;

        // Bire-çok ilişki için navigation property
        public ICollection<IsEmri> IsEmirleri { get; set; } = new List<IsEmri>();
    }
}