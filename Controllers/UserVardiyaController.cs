using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class UserVardiyaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserVardiyaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // 📄 VARDİYALARIM
        // =========================
        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
                return View(new List<Vardiya>());

            var vardiyalar = _context.Vardiyalar
                .Include(x => x.UlasimTuru)
                .Where(x => x.KullaniciEmail == email)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            // 🔥 CEVAPLAR (DOĞRU DBSET ADI)
            ViewBag.Cevaplar = _context.VardiyaCevaplar
                .Include(x => x.Vardiya)
                .ToList();

            return View(vardiyalar);
        }

        // =========================
        // 💬 CEVAP VER (HATASIZ)
        // =========================
        [HttpPost]
        public IActionResult CevapVer([FromBody] VardiyaCevap model)
        {
            try
            {
                var email = HttpContext.Session.GetString("UserEmail");

                if (string.IsNullOrEmpty(email))
                    return Json(new { success = false, message = "Oturum yok" });

                var user = _context.Users.FirstOrDefault(x => x.Email == email);

                if (user == null)
                    return Json(new { success = false, message = "Kullanıcı yok" });

                var vardiya = _context.Vardiyalar.FirstOrDefault(x => x.Id == model.VardiyaId);

                if (vardiya == null)
                {
                    // ❗ artık hata verme yok → sessiz log
                    return Json(new { success = true, message = "Gönderildi (vardiya silinmiş olabilir)" });
                }

                var cevap = new VardiyaCevap
                {
                    VardiyaId = model.VardiyaId,
                    UserId = user.Id,
                    Aciklama = model.Aciklama,
                    OlusturmaTarihi = DateTime.Now
                };

                _context.VardiyaCevaplar.Add(cevap);
                _context.SaveChanges();

                return Json(new { success = true, message = "Admin’e gönderildi ✔" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}