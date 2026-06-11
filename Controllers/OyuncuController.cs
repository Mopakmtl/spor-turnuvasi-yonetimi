using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaYonetimi.Data;
using TurnuvaYonetimi.Models;

namespace TurnuvaYonetimi.Controllers
{
    public class OyuncuController : Controller
    {
        private readonly AppDbContext _db;
        public OyuncuController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var oyuncular = _db.Oyuncular.Include(o => o.Takim).OrderBy(o => o.AdSoyad).ToList();
            return View(oyuncular);
        }

        public IActionResult Create()
        {
            ViewBag.Takimlar = _db.Takimlar.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Oyuncu oyuncu)
        {
            if (ModelState.IsValid)
            {
                _db.Oyuncular.Add(oyuncu);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Takimlar = _db.Takimlar.ToList();
            return View(oyuncu);
        }

        public IActionResult Edit(int id)
        {
            var oyuncu = _db.Oyuncular.Find(id);
            if (oyuncu == null) return NotFound();
            ViewBag.Takimlar = _db.Takimlar.ToList();
            return View(oyuncu);
        }

        [HttpPost]
        public IActionResult Edit(Oyuncu oyuncu)
        {
            if (ModelState.IsValid)
            {
                _db.Oyuncular.Update(oyuncu);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Takimlar = _db.Takimlar.ToList();
            return View(oyuncu);
        }

        public IActionResult Delete(int id)
        {
            var oyuncu = _db.Oyuncular.Include(o => o.Takim).FirstOrDefault(o => o.Id == id);
            return oyuncu == null ? NotFound() : View(oyuncu);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var oyuncu = _db.Oyuncular.Find(id);
            if (oyuncu != null) { _db.Oyuncular.Remove(oyuncu); _db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}
