namespace mvcprojesi1.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;

        // Roller tablosuna bağlı foreign key
        public int RolId { get; set; }
        public Rol? Rol { get; set; }
    }
}