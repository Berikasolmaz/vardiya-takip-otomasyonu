using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace vardiyatakipotomasyonu.Models
{
    [Table("Raporlar")]
    public class Rapor
    {
        public int Id { get; set; }

        [Required]
        public string RaporAdi { get; set; }

        public string RaporTipi { get; set; }
        public DateTime? Tarih { get; set; }

        public string? Aciklama { get; set; }

        public DateTime OlusturmaTarihi { get; set; }
    }
}