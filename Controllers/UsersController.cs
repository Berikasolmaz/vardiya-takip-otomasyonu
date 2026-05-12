using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // 👤 DASHBOARD
        // =========================
        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var bugun = DateTime.Now;
            var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
            var haftaBasi = bugun.AddDays(-(int)bugun.DayOfWeek);

            // =========================
            // 📊 İZİN İSTATİSTİKLERİ (NULL SAFE)
            // =========================
            ViewBag.ToplamIzin = _context.IzinTalepleri
                .Count(x => x.OlusturanKullanici == email);

            ViewBag.BekleyenIzin = _context.IzinTalepleri
                .Count(x => x.OlusturanKullanici == email && x.Durum == "Beklemede");

            ViewBag.OnaylananIzin = _context.IzinTalepleri
                .Count(x => x.OlusturanKullanici == email && x.Durum == "Onaylandı");

            ViewBag.ReddedilenIzin = _context.IzinTalepleri
                .Count(x => x.OlusturanKullanici == email && x.Durum == "Reddedildi");

            // =========================
            // 📅 SON İZİNLER (NULL SAFE)
            // =========================
            ViewBag.SonIzinler = _context.IzinTalepleri
                .Where(x => x.OlusturanKullanici == email)
                .OrderByDescending(x => x.Id)
                .Take(5)
                .ToList() ?? new List<IzinTalebi>();

            // =========================
            // 🕒 VARDİYA İSTATİSTİKLERİ
            // =========================
            ViewBag.BuAyVardiya = _context.Vardiyalar
                .Count(x => x.KullaniciEmail == email && x.Tarih >= ayBasi);

            ViewBag.BuHaftaVardiya = _context.Vardiyalar
                .Count(x => x.KullaniciEmail == email && x.Tarih >= haftaBasi);

            ViewBag.ToplamVardiya = _context.Vardiyalar
                .Count(x => x.KullaniciEmail == email);

            // =========================
            // 👤 USER NAME (NULL SAFE)
            // =========================
            ViewBag.UserName =
                HttpContext.Session.GetString("UserName") ?? "Kullanıcı";

            return View();
        }

        // =========================
        // 👤 PROFİL
        // =========================
        public IActionResult Profile()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user = _context.Users
                .FirstOrDefault(x => x.Email == email);

            return View(user);
        }

        // =========================
        // 📩 İZİN LİSTESİ
        // =========================
        public IActionResult MyLeaves()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var liste = _context.IzinTalepleri
                .Where(x => x.OlusturanKullanici == email)
                .OrderByDescending(x => x.Id)
                .ToList() ?? new List<IzinTalebi>();

            return View(liste);
        }

        // =========================
        // 🕒 VARDİYALARIM
        // =========================
        public IActionResult Vardiyalarim()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var liste = _context.Vardiyalar
                .Where(x => x.KullaniciEmail == email)
                .OrderByDescending(x => x.Tarih)
                .ToList() ?? new List<Vardiya>();

            return View(liste);
        }
    }
}