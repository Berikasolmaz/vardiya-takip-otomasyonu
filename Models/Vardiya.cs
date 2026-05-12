using System;
using System.ComponentModel.DataAnnotations;

namespace vardiyatakipotomasyonu.Models
{
    public class Vardiya
    {
        [Key]
        public int Id { get; set; }
        public int? UserId { get; set; }   // 🔥 ÖNEMLİ


        [Required]
        public string PersonelAdi { get; set; }

        [Required]
        public string VardiyaTipi { get; set; }

        [Required]
        public DateTime Tarih { get; set; }

        [Required]
        public TimeSpan BaslangicSaat { get; set; }

        [Required]
        public TimeSpan BitisSaat { get; set; }

        [Required]
        public string Durum { get; set; }
        public string KullaniciEmail { get; set; }
        public string? Tip { get; set; }
        public int? UlasimTuruId { get; set; }   // nullable yap

        public UlasimTuru? UlasimTuru { get; set; }  // nullable yap


    }
}