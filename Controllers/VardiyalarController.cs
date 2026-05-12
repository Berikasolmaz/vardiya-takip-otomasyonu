using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class VardiyalarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VardiyalarController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // 📋 VARDİYA LİSTE
        // =========================
        public IActionResult Index()
        {
            var vardiyalar = _context.Vardiyalar
                .OrderByDescending(x => x.Tarih)
                .ToList();

            var cevaplar = _context.VardiyaCevaplar
                .ToList();

            ViewBag.Cevaplar = cevaplar;

            return View(vardiyalar);
        }

        // =========================
        // ➕ CREATE
        // =========================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Users = _context.Users.ToList();
            ViewBag.UlasimTurleri = _context.UlasimTurleri.ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vardiya model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Users = _context.Users.ToList();
                    ViewBag.UlasimTurleri = _context.UlasimTurleri.ToList();

                    return View(model);
                }

                _context.Vardiyalar.Add(model);

                _context.SaveChanges();

                TempData["Success"] = "Vardiya başarıyla oluşturuldu";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Users = _context.Users.ToList();
                ViewBag.UlasimTurleri = _context.UlasimTurleri.ToList();

                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);

                return View(model);
            }
        }

        // =========================
        // ✏ EDIT
        // =========================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var vardiya = _context.Vardiyalar
                .FirstOrDefault(x => x.Id == id);

            if (vardiya == null)
                return NotFound();

            ViewBag.Users = _context.Users.ToList();
            ViewBag.UlasimTurleri = _context.UlasimTurleri.ToList();

            return View(vardiya);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Vardiya model)
        {
            try
            {
                var vardiya = _context.Vardiyalar
                    .FirstOrDefault(x => x.Id == model.Id);

                if (vardiya == null)
                    return NotFound();

                vardiya.PersonelAdi = model.PersonelAdi;
                vardiya.VardiyaTipi = model.VardiyaTipi;
                vardiya.BaslangicSaat = model.BaslangicSaat;
                vardiya.BitisSaat = model.BitisSaat;
                vardiya.Tarih = model.Tarih;
                vardiya.Durum = model.Durum;
                vardiya.KullaniciEmail = model.KullaniciEmail;
                vardiya.UlasimTuruId = model.UlasimTuruId;

                _context.SaveChanges();

                TempData["Success"] = "Vardiya güncellendi";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Users = _context.Users.ToList();
                ViewBag.UlasimTurleri = _context.UlasimTurleri.ToList();

                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);

                return View(model);
            }
        }

        // =========================
        // 🗑 DELETE
        // =========================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var vardiya = _context.Vardiyalar
                .FirstOrDefault(x => x.Id == id);

            if (vardiya == null)
                return NotFound();

            return View(vardiya);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var vardiya = _context.Vardiyalar
                .FirstOrDefault(x => x.Id == id);

            if (vardiya == null)
                return NotFound();

            _context.Vardiyalar.Remove(vardiya);

            _context.SaveChanges();

            TempData["Success"] = "Vardiya silindi";

            return RedirectToAction("Index");
        }
    }
}