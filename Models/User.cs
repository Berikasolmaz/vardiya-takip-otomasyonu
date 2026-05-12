using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace vardiyatakipotomasyonu.Models
{
    public class User
    {
        [Key] // Birincil anahtar olduğunu belirtiyoruz
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad gereklidir")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "E-posta gereklidir")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta formatı")]
        [Column("Eposta")]
        public string Email { get; set; }

        // Formdan gelen ham şifreyi tutmak için (Eğer sadece hash kullanacaksanız bunu kaldırabilirsiniz)
        public string Sifre { get; set; }

        // Güvenlik için şifrenin hashlenmiş hali
        public string PasswordHash { get; set; }

        [Required]
        public string Rol { get; set; }
    }
}