using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;
using Microsoft.AspNetCore.Http;

namespace vardiyatakipotomasyonu.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string sifre, string role)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(role))
            {
                ViewBag.Error = "Lütfen e-posta, şifre ve rol alanlarını doldurun.";
                return View();
            }

            var user = _context.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Kullanıcı bulunamadı.";
                return View();
            }

            // 🔐 ŞİFRE KONTROLÜ (GÜNCELLENDİ)
            bool isPasswordCorrect = false;

            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                // Hash varsa hash ile doğrula
                var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, sifre);
                if (result != PasswordVerificationResult.Failed)
                {
                    isPasswordCorrect = true;
                }
            }
            else if (!string.IsNullOrEmpty(user.Sifre))
            {
                // Hash boş ama 'Sifre' kolonu doluysa (Düz metin kontrolü)
                if (user.Sifre == sifre)
                {
                    isPasswordCorrect = true;
                }
            }

            if (!isPasswordCorrect)
            {
                ViewBag.Error = "E-posta veya şifre hatalı.";
                return View();
            }

            // 🔥 ROL KONTROLÜ
            var dbRole = (user.Rol ?? "User").Trim().ToLower();
            var selectedRole = role.Trim().ToLower();

            if (dbRole != selectedRole)
            {
                ViewBag.Error = "Yanlış rol seçimi! Lütfen doğru girişi seçin.";
                return View();
            }

            // SESSION İŞLEMLERİ
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.AdSoyad ?? "Kullanıcı");
            HttpContext.Session.SetString("UserRole", user.Rol);

            if (dbRole == "admin")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Dashboard", "Users");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Sifre) || string.IsNullOrWhiteSpace(model.AdSoyad))
            {
                ViewBag.Error = "Tüm alanları doldurmanız gerekmektedir.";
                return View(model);
            }

            if (model.Sifre.Length < 6)
            {
                ViewBag.Error = "Şifre en az 6 karakter olmalıdır.";
                return View(model);
            }

            var existing = _context.Users.Any(x => x.Email == model.Email);
            if (existing)
            {
                ViewBag.Error = "Bu e-posta zaten kayıtlı.";
                return View(model);
            }

            try
            {
                var newUser = new User
                {
                    AdSoyad = model.AdSoyad,
                    Email = model.Email,
                    Rol = "User",
                    Sifre = model.Sifre // Ham şifreyi de modele ekledik
                };

                // Şifreyi hashle
                newUser.PasswordHash = _hasher.HashPassword(newUser, model.Sifre);

                _context.Users.Add(newUser);

                // Bildirim ekle
                _context.Bildirimler.Add(new Bildirim
                {
                    Baslik = "Yeni Kayıt",
                    Mesaj = $"{newUser.AdSoyad} kayıt oldu.",
                    Gonderen = "Sistem",
                    Tip = "Kayıt",
                    Okundu = false,
                    Tarih = DateTime.Now
                });

                _context.SaveChanges();

                TempData["Success"] = "Kayıt başarılı, giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }
            catch (System.Exception ex)
            {
                ViewBag.Error = "Kayıt hatası: " + ex.Message;
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}