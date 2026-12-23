using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvcprojesi1.Models
{
    public class IsEmri
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [Display(Name = "Plaka")]
        public string Plaka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Araç modeli zorunludur.")]
        [Display(Name = "Araç Modeli")]
        public string AracModeli { get; set; } = string.Empty;

        [Display(Name = "Arıza / Talep Açıklaması")]
        public string? TalepAciklamasi { get; set; }

        [Display(Name = "Yapılan İşlem")]
        public string? IslemAciklamasi { get; set; }

        [Display(Name = "Durum")]
        public string? Durum { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Parça Tutarı")]
        public decimal ParcaTutari { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "İşçilik Tutarı")]
        public decimal IscilikTutari { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Toplam Tutar")]
        public decimal ToplamTutar { get; set; }

        [Display(Name = "Dekont Yolu")]
        public string? DekontYolu { get; set; }

        public string? KullaniciId { get; set; }

        [Display(Name = "Servis Kategorisi")]
        public int ServisKategorisiId { get; set; }
        public ServisKategorisi? ServisKategorisi { get; set; }

        [Display(Name = "Servis Durumu")]
        public int ServisDurumuId { get; set; }
        public ServisDurumu? ServisDurumu { get; set; }

        // Soft Delete alanları
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}