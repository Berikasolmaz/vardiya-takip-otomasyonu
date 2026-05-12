using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Models
{
    public class VardiyaCevap
    {
        public int Id { get; set; }
        public int UserId { get; set; }   // ❗ nullable değil
        public int? VardiyaId { get; set; }   // 🔥 önemli

        public Vardiya? Vardiya { get; set; }

        public int VardiyaDurumTipiId { get; set; }
        public VardiyaDurumTipi? VardiyaDurumTipi { get; set; }

        public string? Aciklama { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    }
}