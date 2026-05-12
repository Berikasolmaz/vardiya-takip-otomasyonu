namespace vardiyatakipotomasyonu.Models
{
    public class VardiyaDurumTipi
    {
        public int Id { get; set; }

        public string Ad { get; set; }   // Katılıyorum, Katılamıyorum vs

        public string Kod { get; set; }  // ACCEPTED, REJECTED vs
    }
}