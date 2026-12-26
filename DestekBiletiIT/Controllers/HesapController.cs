using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using DestekBiletiIT.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DestekBiletiIT.Controllers
{
    public class HesapController : Controller
    {
        private readonly AppDbContext _db;

        public HesapController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Giris()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                ViewBag.Hata = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return View();
            }

            // Soft Delete: Silinmiş (SilindiMi == true) kullanıcı giriş yapamaz
            var kullanici = _db.Kullanicilar.FirstOrDefault(k =>
                !k.SilindiMi &&
                k.KullaniciAdi == kullaniciAdi.Trim() &&
                k.Sifre == sifre);

            if (kullanici == null)
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı (veya hesap silinmiş).";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new Claim(ClaimTypes.Name, kullanici.KullaniciAdi),
                new Claim(ClaimTypes.Role, kullanici.Rol ?? "Kullanici")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Kayit(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                ViewBag.Hata = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return View();
            }

            string temizAd = kullaniciAdi.Trim();
            if (_db.Kullanicilar.Any(k => !k.SilindiMi && k.KullaniciAdi == temizAd))
            {
                ViewBag.Hata = "Bu kullanıcı adı zaten alınmış.";
                return View();
            }

            var yeni = new Kullanici
            {
                KullaniciAdi = temizAd,
                Sifre = sifre,
                RolId = 2, // SSMS dbo.Roller tablosunda: 1=Admin, 2=Kullanici
                Rol = "Kullanici",
                SilindiMi = false
            };

            _db.Kullanicilar.Add(yeni);
            _db.SaveChanges();

            TempData["BasariMesaji"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction(nameof(Giris));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Giris));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult RolPaneli()
        {
            // 1. Aktif kullanıcıları ana liste olarak gönder
            var aktifKullanicilar = _db.Kullanicilar
                .Where(k => !k.SilindiMi)
                .OrderBy(k => k.Id)
                .ToList();

            // 2. Soft Delete ile silinen kullanıcılar
            ViewBag.SilinenKullanicilar = _db.Kullanicilar
                .Where(k => k.SilindiMi)
                .OrderBy(k => k.Id)
                .ToList();

            // 3. Soft Delete ile silinen talepler / ilanlar (Biletler)
            ViewBag.SilinenBiletler = _db.Biletler
                .Where(b => b.SilindiMi)
                .OrderByDescending(b => b.Id)
                .ToList();

            return View(aktifKullanicilar);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult RolGuncelle(int id, string yeniRol)
        {
            var kullanici = _db.Kullanicilar.FirstOrDefault(k => k.Id == id && !k.SilindiMi);
            if (kullanici != null)
            {
                if (string.Equals(kullanici.KullaniciAdi, "admin", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["HataMesaji"] = "Ana 'admin' hesabının rolü değiştirilemez.";
                    return RedirectToAction(nameof(RolPaneli));
                }

                kullanici.Rol = (yeniRol == "Admin") ? "Admin" : "Kullanici";
                kullanici.RolId = (yeniRol == "Admin") ? 1 : 2;
                _db.SaveChanges();
                TempData["BasariMesaji"] = $"'{kullanici.KullaniciAdi}' kullanıcısının rolü '{kullanici.Rol}' olarak güncellendi.";
            }

            return RedirectToAction(nameof(RolPaneli));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciSil(int id)
        {
            var kullanici = _db.Kullanicilar.FirstOrDefault(k => k.Id == id && !k.SilindiMi);
            if (kullanici != null)
            {
                if (string.Equals(kullanici.KullaniciAdi, "admin", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["HataMesaji"] = "Ana 'admin' hesabı silinemez.";
                    return RedirectToAction(nameof(RolPaneli));
                }

                kullanici.SilindiMi = true;
                _db.SaveChanges();

                TempData["BasariMesaji"] = $"'{kullanici.KullaniciAdi}' kullanıcısı silindi (Arşive taşındı).";
            }

            return RedirectToAction(nameof(RolPaneli));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciGeriYukle(int id)
        {
            var kullanici = _db.Kullanicilar.FirstOrDefault(k => k.Id == id && k.SilindiMi);
            if (kullanici != null)
            {
                kullanici.SilindiMi = false;
                _db.SaveChanges();

                TempData["BasariMesaji"] = $"'{kullanici.KullaniciAdi}' kullanıcısı başarıyla geri yüklendi!";
            }

            return RedirectToAction(nameof(RolPaneli));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult BiletGeriYukle(int id)
        {
            var bilet = _db.Biletler.FirstOrDefault(b => b.Id == id && b.SilindiMi);
            if (bilet != null)
            {
                bilet.SilindiMi = false;
                _db.SaveChanges();

                TempData["BasariMesaji"] = $"#{bilet.Id} numaralı talep / ilan başarıyla geri yüklendi!";
            }

            return RedirectToAction(nameof(RolPaneli));
        }
    }
}
