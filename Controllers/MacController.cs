using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaYonetimi.Data;
using TurnuvaYonetimi.Models;

namespace TurnuvaYonetimi.Controllers
{
    public class MacController : Controller
    {
        private readonly AppDbContext _db;
        public MacController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var maclar = _db.Maclar
                .Include(m => m.EvSahibiTakim)
                .Include(m => m.DeplasmanTakim)
                .OrderBy(m => m.Hafta).ThenBy(m => m.MacTarihi)
                .ToList();
            return View(maclar);
        }

        public IActionResult MacEkle()
        {
            ViewBag.Takimlar = _db.Takimlar.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult MacEkle(Mac mac)
        {
            if (ModelState.IsValid)
            {
                _db.Maclar.Add(mac);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Takimlar = _db.Takimlar.ToList();
            return View(mac);
        }

        public IActionResult SonucGir(int id)
        {
            var mac = _db.Maclar.Include(m => m.EvSahibiTakim).Include(m => m.DeplasmanTakim).FirstOrDefault(m => m.Id == id);
            return mac == null ? NotFound() : View(mac);
        }

        [HttpPost]
        public IActionResult SonucGir(int id, int evSahibiSkor, int deplasmanSkor)
        {
            var mac = _db.Maclar.Include(m => m.EvSahibiTakim).Include(m => m.DeplasmanTakim).FirstOrDefault(m => m.Id == id);
            if (mac == null) return NotFound();

            mac.EvSahibiSkor = evSahibiSkor;
            mac.DeplasmanSkor = deplasmanSkor;
            mac.OynandiMi = true;

            var ev = mac.EvSahibiTakim;
            var dep = mac.DeplasmanTakim;

            if (evSahibiSkor > deplasmanSkor)
            {
                ev.Puan += 3; ev.Galibiyet++;
                dep.Maglubiyet++;
            }
            else if (evSahibiSkor < deplasmanSkor)
            {
                dep.Puan += 3; dep.Galibiyet++;
                ev.Maglubiyet++;
            }
            else
            {
                ev.Puan += 1; ev.Beraberlik++;
                dep.Puan += 1; dep.Beraberlik++;
            }

            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
