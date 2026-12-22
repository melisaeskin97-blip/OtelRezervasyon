
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonSistemi.Data;
using OtelRezervasyonSistemi.Models;

namespace OtelRezervasyonSistemi.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly OtelDbContext _context;

        public ReservationsController(OtelDbContext context)
        {
            _context = context;
        }

        // Rezervasyonları listeleme
        public async Task<IActionResult> Index()
        {
            var rezervasyonlar = await _context.Rezervasyonlar
                .ToListAsync();

            return View(rezervasyonlar);
        }

        // Yeni rezervasyon formunu açma
        public async Task<IActionResult> Create()
        {
            ViewBag.Odalar = await _context.Odalar
                .Where(o => o.MusaitMi)
                .ToListAsync();

            return View();
        }

        // Rezervasyon oluşturma ve tarih kontrolü
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Rezervasyon rezervasyon)
        {
            // Çıkış tarihi giriş tarihinden sonra olmalı
            if (rezervasyon.CikisTarihi <= rezervasyon.GirisTarihi)
            {
                ModelState.AddModelError(
                    nameof(rezervasyon.CikisTarihi),
                    "Çıkış tarihi giriş tarihinden sonra olmalıdır.");
            }

            // Geçmiş tarihli rezervasyonu engelle
            if (rezervasyon.GirisTarihi.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(rezervasyon.GirisTarihi),
                    "Giriş tarihi bugünden önce olamaz.");
            }

            // Seçilen oda mevcut mu?
            var oda = await _context.Odalar
                .FirstOrDefaultAsync(o => o.Id == rezervasyon.OdaId);

            if (oda == null)
            {
                ModelState.AddModelError(
                    nameof(rezervasyon.OdaId),
                    "Lütfen geçerli bir oda seçin.");
            }
            else
            {
                // Aynı odada tarih çakışması var mı?
                bool cakismaVar = await _context.Rezervasyonlar
                    .AnyAsync(r =>
                        r.OdaId == rezervasyon.OdaId &&
                        r.Durum != "İptal Edildi" &&
                        rezervasyon.GirisTarihi < r.CikisTarihi &&
                        rezervasyon.CikisTarihi > r.GirisTarihi);

                if (cakismaVar)
                {
                    ModelState.AddModelError(
                        nameof(rezervasyon.OdaId),
                        "Bu oda seçilen tarihlerde zaten rezerve edilmiş.");
                }
            }

            // Hata yoksa rezervasyonu kaydet
            if (ModelState.IsValid)
            {
                rezervasyon.Durum = "Beklemede";

                _context.Rezervasyonlar.Add(rezervasyon);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Hata varsa formu tekrar göster
            ViewBag.Odalar = await _context.Odalar
                .Where(o => o.MusaitMi)
                .ToListAsync();

            return View(rezervasyon);
        }
    }
}