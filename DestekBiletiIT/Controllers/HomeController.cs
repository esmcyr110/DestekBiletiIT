using System;
using System.Linq;
using System.Security.Claims;
using DestekBiletiIT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DestekBiletiIT.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            bool oturumAcik = User.Identity != null && User.Identity.IsAuthenticated;

            if (!oturumAcik)
            {
                var aktifBiletler = _db.Biletler.Where(b => !b.SilindiMi);

                var misafirVm = new DashboardViewModel
                {
                    IsAdmin = false,
                    KullaniciAdi = "Misafir",
                    ToplamTalepSayisi = aktifBiletler.Count(),
                    AcikTalepSayisi = aktifBiletler.Count(b => b.Durum != null && b.Durum.Ad == "Açık"),
                    IslemdekiTalepSayisi = aktifBiletler.Count(b => b.Durum != null && (b.Durum.Ad == "İşlemde" || b.Durum.Ad == "İnceleniyor")),
                    KapaliTalepSayisi = aktifBiletler.Count(b => b.Durum != null && b.Durum.Ad == "Kapalı"),
                    ToplamKullaniciSayisi = _db.Kullanicilar.Count(k => !k.SilindiMi)
                };

                return View(misafirVm);
            }

            bool isAdmin = User.IsInRole("Admin");
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(idStr, out int userId);

            IQueryable<Bilet> sorgu = _db.Biletler
                .Include(b => b.Durum)
                .Include(b => b.Kullanici)
                .Where(b => !b.SilindiMi);

            if (!isAdmin)
            {
                sorgu = sorgu.Where(b => b.KullaniciId == userId);
            }

            var vm = new DashboardViewModel
            {
                IsAdmin = isAdmin,
                KullaniciAdi = User.Identity?.Name ?? "Kullanıcı",
                ToplamTalepSayisi = sorgu.Count(),
                AcikTalepSayisi = sorgu.Count(b => b.Durum != null && b.Durum.Ad == "Açık"),
                IslemdekiTalepSayisi = sorgu.Count(b => b.Durum != null && (b.Durum.Ad == "İşlemde" || b.Durum.Ad == "İnceleniyor")),
                KapaliTalepSayisi = sorgu.Count(b => b.Durum != null && b.Durum.Ad == "Kapalı"),
                ToplamKullaniciSayisi = isAdmin ? _db.Kullanicilar.Count(k => !k.SilindiMi) : 0,
                SonTalepler = sorgu.OrderByDescending(b => b.Id).Take(5).ToList()
            };

            return View(vm);
        }
    }
}
