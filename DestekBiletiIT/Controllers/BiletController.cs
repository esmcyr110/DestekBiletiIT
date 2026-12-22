using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using DestekBiletiIT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DestekBiletiIT.Controllers
{
    [Authorize]
    public class BiletController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public BiletController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private int AktifKullaniciId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        private IQueryable<Bilet> FiltreliSorguOlustur(
            string? arama,
            int? durumId,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            bool isAdmin = User.IsInRole("Admin");
            int userId = AktifKullaniciId();

            IQueryable<Bilet> query = _db.Biletler
                .Include(b => b.Durum)
                .Include(b => b.Kullanici)
                .Where(b => !b.SilindiMi);

            if (!isAdmin)
            {
                query = query.Where(b => b.KullaniciId == userId);
            }

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string aranan = arama.Trim();
                query = query.Where(b =>
                    b.Baslik.Contains(aranan) ||
                    b.Aciklama.Contains(aranan) ||
                    (b.Kullanici != null && b.Kullanici.KullaniciAdi.Contains(aranan)));
            }

            if (durumId.HasValue && durumId.Value > 0)
            {
                query = query.Where(b => b.DurumId == durumId.Value);
            }

            if (baslangicTarihi.HasValue)
            {
                DateTime bas = baslangicTarihi.Value.Date;
                query = query.Where(b => b.OlusturmaTarihi >= bas);
            }

            if (bitisTarihi.HasValue)
            {
                DateTime son = bitisTarihi.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(b => b.OlusturmaTarihi <= son);
            }

            return query.OrderByDescending(b => b.Id);
        }

        [HttpGet]
        public IActionResult Index(
            string? arama,
            int? durumId,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            try
            {
                ViewBag.Durumlar = _db.Durumlar.ToList();
                ViewBag.Arama = arama;
                ViewBag.SeciliDurumId = durumId;
                ViewBag.BaslangicTarihi = baslangicTarihi?.ToString("yyyy-MM-dd");
                ViewBag.BitisTarihi = bitisTarihi?.ToString("yyyy-MM-dd");
                ViewBag.FiltreAktif = !string.IsNullOrWhiteSpace(arama) ||
                                      (durumId.HasValue && durumId.Value > 0) ||
                                      baslangicTarihi.HasValue ||
                                      bitisTarihi.HasValue;

                var liste = FiltreliSorguOlustur(arama, durumId, baslangicTarihi, bitisTarihi).ToList();
                return View(liste);
            }
            catch (Exception ex)
            {
                ViewBag.Durumlar = new List<Durum>();
                ViewBag.Hata = "Veritabanı sorgu hatası: " + (ex.InnerException?.Message ?? ex.Message);
                return View(new List<Bilet>());
            }
        }

        [HttpGet]
        [Authorize(Roles = "Kullanici")]
        public IActionResult Ekle()
        {
            return View(new Bilet());
        }

        [HttpPost]
        [Authorize(Roles = "Kullanici")]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(Bilet bilet, IFormFile? belge)
        {
            if (ModelState.IsValid)
            {
                if (belge != null && belge.Length > 0)
                {
                    string klasorYolu = Path.Combine(_env.WebRootPath, "belgeler");
                    if (!Directory.Exists(klasorYolu))
                    {
                        Directory.CreateDirectory(klasorYolu);
                    }

                    string uzanti = Path.GetExtension(belge.FileName);
                    string benzersizAd = $"{Guid.NewGuid()}{uzanti}";
                    string tamYol = Path.Combine(klasorYolu, benzersizAd);

                    using (var stream = new FileStream(tamYol, FileMode.Create))
                    {
                        belge.CopyTo(stream);
                    }

                    bilet.BelgeYolu = "/belgeler/" + benzersizAd;
                }

                var acikDurum = _db.Durumlar.FirstOrDefault(d => d.Ad == "Açık")
                                ?? _db.Durumlar.OrderBy(d => d.Id).FirstOrDefault();

                bilet.DurumId = acikDurum?.Id;
                bilet.KullaniciId = AktifKullaniciId();
                bilet.Karar = "Açık";
                bilet.OlusturmaTarihi = DateTime.Now;
                bilet.SilindiMi = false;

                _db.Biletler.Add(bilet);
                _db.SaveChanges();

                TempData["BasariMesaji"] = "İsteğiniz 'Açık' durumuyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            return View(bilet);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ExcelIndir()
        {
            var biletler = FiltreliSorguOlustur(null, null, null, null).ToList();
            var sb = new StringBuilder();

            sb.AppendLine("<html><head><meta charset='utf-8'></head><body>");
            sb.AppendLine("<table border='1'>");
            sb.AppendLine("<tr><th>ID</th><th>Gönderen</th><th>Başlık</th><th>Açıklama</th><th>Durum</th><th>Kapanış / Red Sebebi</th><th>Admin Cevabı</th><th>Tarih</th></tr>");

            foreach (var b in biletler)
            {
                sb.AppendLine("<tr>" +
                              $"<td>{b.Id}</td>" +
                              $"<td>{WebUtility.HtmlEncode(b.Kullanici?.KullaniciAdi ?? "-")}</td>" +
                              $"<td>{WebUtility.HtmlEncode(b.Baslik)}</td>" +
                              $"<td>{WebUtility.HtmlEncode(b.Aciklama)}</td>" +
                              $"<td>{WebUtility.HtmlEncode(b.Durum?.Ad ?? "Açık")}</td>" +
                              $"<td>{WebUtility.HtmlEncode(b.RedAciklamasi ?? "-")}</td>" +
                              $"<td>{WebUtility.HtmlEncode(b.AdminCevabi ?? "-")}</td>" +
                              $"<td>{b.OlusturmaTarihi:dd.MM.yyyy HH:mm}</td>" +
                              "</tr>");
            }

            sb.AppendLine("</table></body></html>");

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "application/vnd.ms-excel", $"Destek_Istekleri_{DateTime.Now:yyyyMMdd_HHmm}.xls");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult PdfRapor()
        {
            return View(FiltreliSorguOlustur(null, null, null, null).ToList());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DurumGuncelle(int id, int durumId, string? kapanisSebebi)
        {
            var bilet = _db.Biletler.Find(id);
            var secilenDurum = _db.Durumlar.Find(durumId);

            if (bilet != null && secilenDurum != null)
            {
                bool kapaliMi = string.Equals(secilenDurum.Ad?.Trim(), "Kapalı", StringComparison.OrdinalIgnoreCase);

                if (kapaliMi && string.IsNullOrWhiteSpace(kapanisSebebi))
                {
                    TempData["HataMesaji"] = "Durumu 'Kapalı' yaparken kapanış / red sebebini yazmalısınız.";
                    return RedirectToAction(nameof(Index));
                }

                bilet.DurumId = durumId;
                bilet.Karar = secilenDurum.Ad;
                bilet.RedAciklamasi = kapaliMi ? kapanisSebebi?.Trim() : null;
                _db.SaveChanges();

                TempData["BasariMesaji"] = $"#{bilet.Id} numaralı isteğin durumu '{secilenDurum.Ad}' olarak güncellendi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Cevapla(int id, string adminCevabi)
        {
            var bilet = _db.Biletler.Find(id);
            if (bilet != null)
            {
                if (string.IsNullOrWhiteSpace(adminCevabi))
                {
                    TempData["HataMesaji"] = "Cevap metni boş bırakılamaz.";
                    return RedirectToAction(nameof(Index));
                }

                bilet.AdminCevabi = adminCevabi.Trim();
                bilet.CevapTarihi = DateTime.Now;
                _db.SaveChanges();

                TempData["BasariMesaji"] = $"#{bilet.Id} numaralı isteğe cevap kaydedildi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var bilet = _db.Biletler.Find(id);
            if (bilet != null)
            {
                bilet.SilindiMi = true;
                _db.SaveChanges();
                TempData["BasariMesaji"] = "İstek silindi (Soft Delete uygulandı, veritabanında arşivlendi).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
