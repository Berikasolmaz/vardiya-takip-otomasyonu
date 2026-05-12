using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Vardiya> Vardiyalar { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Rapor> Raporlar { get; set; }
        public DbSet<Bildirim> Bildirimler { get; set; }
        public DbSet<SystemSettings> SystemSettings { get; set; }

        // 🔥 TEK VE DOĞRU İZİN TABLOSU
        public DbSet<IzinTalebi> IzinTalepleri { get; set; }
        public DbSet<UlasimTuru> UlasimTurleri { get; set; }
        public DbSet<VardiyaDurumTipi> VardiyaDurumTipleri { get; set; }
        public DbSet<VardiyaCevap> VardiyaCevaplar { get; set; }
        public DbSet<UserVardiya> UserVardiyalar { get; set; }
    }
}