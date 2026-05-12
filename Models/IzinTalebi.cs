using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace vardiyatakipotomasyonu.Models
{
    public class IzinTalebi
    {
        public int Id { get; set; }
        public string PersonelAdi { get; set; }
        public string? IzinTuru { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public string? Aciklama { get; set; }
        public string Durum { get; set; } = "Bekliyor";
        public DateTime? Tarih { get; set; }
        public string OlusturanKullanici { get; set; }
    }

}