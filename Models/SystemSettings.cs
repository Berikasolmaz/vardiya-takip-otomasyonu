namespace vardiyatakipotomasyonu.Models
{
    public class SystemSettings
    {
        public int Id { get; set; }

        public string FirmaAdi { get; set; }

        public string CalismaSaati { get; set; } // "08:00 - 18:00"

        public string DefaultBaslangic { get; set; } // "08:00"
        public string DefaultBitis { get; set; }     // "17:00"

        public int HaftalikGun { get; set; } // 5 / 6

        public bool OtomatikVardiya { get; set; }

    }
}