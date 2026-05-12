using Microsoft.AspNetCore.Mvc;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;

namespace vardiyatakipotomasyonu.Controllers
{
    public class PersonelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PersonelController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var liste = _context.Personeller.ToList();
            return View(liste);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Personel model)
        {
            _context.Personeller.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var personel = _context.Personeller.Find(id);
            return View(personel);
        }

        [HttpPost]
        public IActionResult Edit(Personel model)
        {
            _context.Personeller.Update(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var personel = _context.Personeller.Find(id);
            _context.Personeller.Remove(personel);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}