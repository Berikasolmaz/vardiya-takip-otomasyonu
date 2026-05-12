using Microsoft.AspNetCore.Mvc;
using vardiyatakipotomasyonu.Data;
namespace vardiyatakipotomasyonu.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;

            ViewBag.ToplamPersonel = _context.Users.Count();

            ViewBag.BugunVardiya = _context.Vardiyalar.Count(x => x.Tarih == today);

            ViewBag.IzinBekleyen = _context.IzinTalepleri.Count(x => x.Durum == "Beklemede");
            ViewBag.IzinOnay = _context.IzinTalepleri.Count(x => x.Durum == "Onaylandı");
            ViewBag.IzinRed = _context.IzinTalepleri.Count(x => x.Durum == "Reddedildi");

            ViewBag.SonIzinler = _context.IzinTalepleri
                .OrderByDescending(x => x.Id)
                .Take(6)
                .ToList();

            ViewBag.BugunVardiyalar = _context.Vardiyalar
                .Where(x => x.Tarih == today)
                .OrderByDescending(x => x.Id)
                .Take(10)
                .ToList();

            ViewBag.Sabah = _context.Vardiyalar.Count(x => x.Tip == "Sabah");
            ViewBag.Ogle = _context.Vardiyalar.Count(x => x.Tip == "Öğle");
            ViewBag.Gece = _context.Vardiyalar.Count(x => x.Tip == "Gece");

            return View();
        }
    }
}