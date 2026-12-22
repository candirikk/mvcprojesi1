namespace mvcprojesi1.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string RolAdi { get; set; } = string.Empty;

        // Bir role bağlı birden fazla kullanıcı bulunabilir
        public ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
    }
}