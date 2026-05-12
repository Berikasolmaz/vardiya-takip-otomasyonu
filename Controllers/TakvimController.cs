using Microsoft.AspNetCore.Mvc;
using vardiyatakipotomasyonu.Data;

namespace vardiyatakipotomasyonu.Controllers
{
    public class TakvimController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TakvimController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetEvents()
        {
            var events = _context.Vardiyalar.Select(v => new
            {
                id = v.Id,
                title = v.PersonelAdi + " - " + v.VardiyaTipi,
                start = v.Tarih.ToString("yyyy-MM-dd") + "T" + v.BaslangicSaat.ToString(),
                end = v.Tarih.ToString("yyyy-MM-dd") + "T" + v.BitisSaat.ToString()
            }).ToList();

            return Json(events);
        }
    }
}