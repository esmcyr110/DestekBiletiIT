using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using DestekBiletiIT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DestekBiletiIT.Controllers
{
    [Authorize(Roles = "Admin")]
    public class YetkiController : Controller
    {
        private readonly AppDbContext _db;

        public YetkiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var liste = await _db.Kullanicilar.OrderBy(x => x.Id).ToListAsync();
            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(int id, string yeniRol)
        {
            var hedef = await _db.Kullanicilar.FindAsync(id);
            if (hedef == null)
                return NotFound();

            int aktifAdminId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int aid) ? aid : 0;

            if (hedef.Rol == "Admin" && hedef.Id != aktifAdminId)
            {
                TempData["HataMesaji"] = "Başka bir Admin kullanıcısının rolü değiştirilemez.";
                return RedirectToAction(nameof(Index));
            }

            if (yeniRol != "Admin" && yeniRol != "Kullanici")
                return BadRequest();

            hedef.Rol = yeniRol;
            await _db.SaveChangesAsync();

            TempData["BasariMesaji"] = $"{hedef.KullaniciAdi} kullanıcısının rolü '{yeniRol}' yapıldı.";
            return RedirectToAction(nameof(Index));
        }
    }
}