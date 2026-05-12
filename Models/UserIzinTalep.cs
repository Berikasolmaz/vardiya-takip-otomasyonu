using System;
using System.ComponentModel.DataAnnotations;

namespace vardiyatakipotomasyonu.Models
{
    public class UserIzinTalep
    {
        public int Id { get; set; }

        [Required]
        public string KullaniciEmail { get; set; }

        [Required]
        public string KullaniciAdSoyad { get; set; }

        [Required]
        public string IzinTipi { get; set; }

        [Required]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        public DateTime BitisTarihi { get; set; }

        public string Aciklama { get; set; }

        public string Durum { get; set; } = "Beklemede";

        public DateTime TalepTarihi { get; set; } = DateTime.Now;
    }
}