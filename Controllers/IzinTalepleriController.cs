using Microsoft.AspNetCore.Mvc;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class IzinTalepleriController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IzinTalepleriController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // 🔔 BİLDİRİM (SAFE)
        // =========================
        private void BildirimOlustur(string baslik, string mesaj, string tip, string gonderen)
        {
            var bildirim = new Bildirim
            {
                Baslik = baslik,
                Mesaj = mesaj,
                Tip = tip,
                Tarih = DateTime.Now,
                Okundu = false,
                Gonderen = string.IsNullOrEmpty(gonderen) ? "Sistem" : gonderen
            };

            _context.Bildirimler.Add(bildirim);
            _context.SaveChanges();
        }

        // =========================
        // ADMIN LIST
        // =========================
        public IActionResult AdminPanel()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
                return RedirectToAction("Dashboard", "Users");

            var liste = _context.IzinTalepleri
                .OrderByDescending(x => x.Id)
                .ToList();

            return View(liste);
        }

        // =========================
        // BEKLEYENLER
        // =========================
        public IActionResult GelenTalepler()
        {
            var liste = _context.IzinTalepleri
                .Where(x => x.Durum == "Beklemede")
                .OrderByDescending(x => x.Id)
                .ToList();

            return View(liste);
        }

        // =========================
        // ONAY
        // =========================
        public IActionResult Onayla(int id)
        {
            var talep = _context.IzinTalepleri.FirstOrDefault(x => x.Id == id);

            if (talep == null)
                return RedirectToAction("GelenTalepler");

            talep.Durum = "Onaylandı";
            _context.SaveChanges();

            BildirimOlustur(
                "İzin Onaylandı",
                "İzin talebiniz onaylandı",
                "İzin",
                "Admin"
            );

            return RedirectToAction("GelenTalepler");
        }

        // =========================
        // RED
        // =========================
        public IActionResult Reddet(int id)
        {
            var talep = _context.IzinTalepleri.FirstOrDefault(x => x.Id == id);

            if (talep == null)
                return RedirectToAction("GelenTalepler");

            talep.Durum = "Reddedildi";
            _context.SaveChanges();

            BildirimOlustur(
                "İzin Reddedildi",
                "İzin talebiniz reddedildi",
                "İzin",
                "Admin"
            );

            return RedirectToAction("GelenTalepler");
        }
    }
}