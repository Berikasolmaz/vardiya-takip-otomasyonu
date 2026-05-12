using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class UserIzinController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserIzinController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // 📋 USER LIST
        // =========================
        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var liste = _context.IzinTalepleri
                .Where(x => x.OlusturanKullanici == email)
                .OrderByDescending(x => x.Id)
                .ToList();

            return View(liste);
        }

        // =========================
        // ➕ CREATE GET
        // =========================
        [HttpGet]
        public IActionResult Create()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var name = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            return View(new IzinTalebi
            {
                PersonelAdi = name
            });
        }

        // =========================
        // ➕ CREATE POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IzinTalebi model)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var name = HttpContext.Session.GetString("UserName");

            // 🔥 SADECE BURAYI GÜÇLENDİRDİM
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized(); // login'e redirect yerine patlamayı engeller
            }

            if (string.IsNullOrWhiteSpace(model.IzinTuru))
            {
                ModelState.AddModelError("IzinTuru", "İzin türü seçiniz.");
                return View(model);
            }

            model.OlusturanKullanici = email;
            model.PersonelAdi = name ?? "Bilinmiyor";
            model.Durum = "Beklemede";
            model.Tarih = DateTime.Now;

            _context.IzinTalepleri.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}