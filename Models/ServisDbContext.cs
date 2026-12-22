using Microsoft.EntityFrameworkCore;
using mvcprojesi1.Models;

namespace mvcprojesi1.Models
{
    public class ServisDbContext : DbContext
    {
        public ServisDbContext(DbContextOptions<ServisDbContext> options) : base(options)
        {
        }

        // Ana, yardımcı ve yetki tablo setleri
        public DbSet<IsEmri> IsEmirleri { get; set; }
        public DbSet<ServisDurumu> ServisDurumlari { get; set; }
        public DbSet<ServisKategorisi> ServisKategorileri { get; set; }
        public DbSet<Rol> Roller { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }

        // Tabloların başlangıç verilerini tanımlar
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Servis durumu seçenekleri
            modelBuilder.Entity<ServisDurumu>().HasData(
                new ServisDurumu { Id = 1, DurumAdi = "Beklemede", AktifMi = true },
                new ServisDurumu { Id = 2, DurumAdi = "İşlemde", AktifMi = true },
                new ServisDurumu { Id = 3, DurumAdi = "Parça Bekleniyor", AktifMi = true },
                new ServisDurumu { Id = 4, DurumAdi = "Tamamlandı", AktifMi = true }
            );

            // Servis kategori seçenekleri
            modelBuilder.Entity<ServisKategorisi>().HasData(
                new ServisKategorisi { Id = 1, KategoriAdi = "Periyodik Bakım", AktifMi = true },
                new ServisKategorisi { Id = 2, KategoriAdi = "Motor ve Mekanik", AktifMi = true },
                new ServisKategorisi { Id = 3, KategoriAdi = "Elektrik ve Elektronik", AktifMi = true },
                new ServisKategorisi { Id = 4, KategoriAdi = "Kaporta ve Boya", AktifMi = true }
            );

            // Yetki rolleri
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, RolAdi = "Yönetici" },
                new Rol { Id = 2, RolAdi = "Üye" }
            );

            // Test amaçlı başlangıç kullanıcıları
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici { Id = 1, AdSoyad = "Admin Kullanıcı", Email = "admin@servis.local", Sifre = "1234", RolId = 1 },
                new Kullanici { Id = 2, AdSoyad = "Üye Kullanıcı", Email = "uye@servis.local", Sifre = "1234", RolId = 2 }
            );
        }
    }
}