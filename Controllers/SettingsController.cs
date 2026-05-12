using Microsoft.AspNetCore.Mvc;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔥 INDEX (GERÇEK VERİ + DASHBOARD)
        public IActionResult Index()
        {
            var settings = _context.SystemSettings.FirstOrDefault();

            if (settings == null)
            {
                settings = new SystemSettings();
            }

            // 📊 GERÇEK VERİLER
            ViewBag.UserCount = _context.Users.Count();
            ViewBag.VardiyaCount = _context.Vardiyalar.Count();
            ViewBag.BekleyenIzin = _context.IzinTalepleri.Count();

            ViewBag.AktifVardiya = _context.Vardiyalar.Count(x => x.Durum == "Aktif");

            return View(settings);
        }

        // 💾 SAVE
        [HttpPost]
        public IActionResult Save(SystemSettings model)
        {
            var data = _context.SystemSettings.FirstOrDefault();

            if (data == null)
            {
                _context.SystemSettings.Add(model);
            }
            else
            {
                data.FirmaAdi = model.FirmaAdi;
                data.CalismaSaati = model.CalismaSaati;
                data.DefaultBaslangic = model.DefaultBaslangic;
                data.DefaultBitis = model.DefaultBitis;
                data.HaftalikGun = model.HaftalikGun;
                data.OtomatikVardiya = model.OtomatikVardiya;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}