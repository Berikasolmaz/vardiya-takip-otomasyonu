namespace vardiyatakipotomasyonu.Models
{
    public class UserVardiya
    {
        public int Id { get; set; }

        public string PersonelAdi { get; set; }

        public string VardiyaTipi { get; set; }

        public string BaslangicSaat { get; set; }

        public string BitisSaat { get; set; }

        public DateTime Tarih { get; set; }

        public string Durum { get; set; }

        // 🔥 YENİ
        public int? UlasimTuruId { get; set; }
        public UlasimTuru UlasimTuru { get; set; }
    }
}