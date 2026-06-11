using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaYonetimi.Data;

namespace TurnuvaYonetimi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var puanDurumu = _db.Takimlar
                .Include(t => t.EvSahibiMaclar.Where(m => m.OynandiMi))
                .Include(t => t.DeplasmanMaclar.Where(m => m.OynandiMi))
                .OrderByDescending(t => t.Puan)
                .ThenByDescending(t => t.Galibiyet)
                .ToList();

            var haftaninMaclari = _db.Maclar
                .Include(m => m.EvSahibiTakim)
                .Include(m => m.DeplasmanTakim)
                .Where(m => m.Hafta == GetCurrentHafta())
                .OrderBy(m => m.MacTarihi)
                .ToList();

            ViewBag.HaftaninMaclari = haftaninMaclari;
            return View(puanDurumu);
        }

        private int GetCurrentHafta()
        {
            var sonMac = _db.Maclar.OrderByDescending(m => m.Hafta).FirstOrDefault();
            return sonMac?.Hafta ?? 1;
        }
    }
}
