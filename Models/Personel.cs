using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace vardiyatakipotomasyonu.Models
{
    [Table("Personeller")]
    public class Personel
    {
        public int Id { get; set; }

        public string? AdSoyad { get; set; }

        public string? Email { get; set; }

        public string? Telefon { get; set; }

        // 🔥 NULL olabilir
        public string? Departman { get; set; }

        // 🔥 NULL olabilir
        public string? Pozisyon { get; set; }

        // 🔥 NULL olabilir
        public string? VardiyaTipi { get; set; }

        // 🔥 NULL olabilir
        public string? Durum { get; set; } = "Aktif";

        // 🔥 NULL olabilir
        public DateTime? IseBaslamaTarihi { get; set; }
    }
}