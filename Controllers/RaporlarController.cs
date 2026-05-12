using Microsoft.AspNetCore.Mvc;
using vardiyatakipotomasyonu.Data;
using vardiyatakipotomasyonu.Models;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Linq;

namespace vardiyatakipotomasyonu.Controllers
{
    public class RaporlarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RaporlarController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // DASHBOARD
        // =========================
        public IActionResult Index()
        {
            ViewBag.ToplamPersonel = _context.Personeller.Count();
            ViewBag.ToplamIzin = _context.IzinTalepleri.Count();
            ViewBag.ToplamKullanici = _context.Users.Count();

            // =========================
            // DEPARTMAN GRAFİĞİ
            // =========================
            var departmanlar = _context.Personeller
                .GroupBy(x => x.Departman)
                .Select(g => new
                {
                    Departman = g.Key ?? "Bilinmiyor",
                    Sayi = g.Count()
                })
                .ToList();

            ViewBag.DepartmanLabels = departmanlar.Select(x => x.Departman).ToArray();
            ViewBag.DepartmanData = departmanlar.Select(x => x.Sayi).ToArray();

            // =========================
            // AYLIK İZİN GRAFİĞİ (NULL SAFE)
            // =========================
            var aylikIzin = _context.IzinTalepleri
                .Where(x => x.Tarih != null)
                .AsEnumerable()
                .Where(x => x.Tarih.HasValue)
                .GroupBy(x => x.Tarih.Value.Month)
                .Select(g => new
                {
                    Ay = g.Key,
                    Sayi = g.Count()
                })
                .OrderBy(x => x.Ay)
                .ToList();

            ViewBag.AyLabels = aylikIzin.Select(x => x.Ay + ". Ay").ToArray();
            ViewBag.AyData = aylikIzin.Select(x => x.Sayi).ToArray();

            return View();
        }

        // =========================
        // EXCEL EXPORT
        // =========================
        public IActionResult ExcelExport()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Raporlar");

                worksheet.Cell(1, 1).Value = "Ad Soyad";
                worksheet.Cell(1, 2).Value = "Departman";
                worksheet.Cell(1, 3).Value = "Pozisyon";
                worksheet.Cell(1, 4).Value = "Durum";

                var personeller = _context.Personeller.ToList();

                int row = 2;

                foreach (var item in personeller)
                {
                    worksheet.Cell(row, 1).Value = item.AdSoyad;
                    worksheet.Cell(row, 2).Value = item.Departman;
                    worksheet.Cell(row, 3).Value = item.Pozisyon;
                    worksheet.Cell(row, 4).Value = item.Durum;
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "PersonelRapor.xlsx"
                    );
                }
            }
        }

        // =========================
        // PDF EXPORT
        // =========================
        public IActionResult PdfExport()
        {
            MemoryStream ms = new MemoryStream();

            Document doc = new Document(PageSize.A4, 20, 20, 20, 20);
            PdfWriter.GetInstance(doc, ms);

            doc.Open();

            doc.Add(new Paragraph("PERSONEL RAPORU"));
            doc.Add(new Paragraph(" "));

            var personeller = _context.Personeller.ToList();

            foreach (var item in personeller)
            {
                doc.Add(new Paragraph(
                    $"Ad Soyad: {item.AdSoyad} | Departman: {item.Departman} | Pozisyon: {item.Pozisyon}"
                ));
            }

            doc.Close();

            return File(ms.ToArray(), "application/pdf", "PersonelRapor.pdf");
        }
    }
}