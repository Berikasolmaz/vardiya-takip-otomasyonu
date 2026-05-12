using vardiyatakipotomasyonu.Models;

public class AdminDashboardViewModel
{
    public int ToplamPersonel { get; set; }
    public int BugunVardiya { get; set; }
    public int IzinBekleyen { get; set; }
    public int IzinOnay { get; set; }
    public int IzinRed { get; set; }
    public string AliciEmail { get; set; }


    public List<IzinTalebi> SonIzinler { get; set; } = new();
    public List<Vardiya> BugunVardiyalar { get; set; } = new();
}