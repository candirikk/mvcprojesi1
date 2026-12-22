namespace mvcprojesi1.Models
{
    public class ServisDurumu
    {
        public int Id { get; set; }
        public string DurumAdi { get; set; } = string.Empty;
        public bool AktifMi { get; set; } = true;

        // Bire-çok ilişki için navigation property
        public ICollection<IsEmri> IsEmirleri { get; set; } = new List<IsEmri>();
    }
}