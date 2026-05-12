using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace vardiyatakipotomasyonu.Models
{
    [Table("Bildirimler")]
    public class Bildirim
    {
        public int Id { get; set; }

        [Required]
        public string Baslik { get; set; }

        [Required]
        public string Mesaj { get; set; }

        public string Gonderen { get; set; }

        public DateTime Tarih { get; set; }

        public bool Okundu { get; set; }

        public string Tip { get; set; }
    }
}