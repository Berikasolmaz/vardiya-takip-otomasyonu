using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class BildirimlerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BildirimlerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string tip)
        {
            var sorgu = _context.Bildirimler.AsQueryable();

            if (!string.IsNullOrEmpty(tip))
            {
                sorgu = sorgu.Where(x => x.Tip.ToLower() == tip.ToLower());
            }

            var liste = sorgu
                .OrderByDescending(x => x.Tarih)
                .ToList();

            ViewBag.Toplam = _context.Bildirimler.Count();
            ViewBag.Okunmamis = _context.Bildirimler.Count(x => !x.Okundu);
            ViewBag.Okunan = _context.Bildirimler.Count(x => x.Okundu);

            return View(liste ?? new List<Bildirim>());
        }

        public IActionResult OkunduYap(int id)
        {
            var bildirim = _context.Bildirimler.FirstOrDefault(x => x.Id == id);

            if (bildirim != null)
            {
                bildirim.Okundu = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult TumunuOkunduYap()
        {
            var liste = _context.Bildirimler.Where(x => !x.Okundu).ToList();

            foreach (var item in liste)
                item.Okundu = true;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Temizle()
        {
            _context.Bildirimler.RemoveRange(_context.Bildirimler);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}