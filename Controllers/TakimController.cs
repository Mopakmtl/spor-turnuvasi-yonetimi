using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaYonetimi.Data;
using TurnuvaYonetimi.Models;

namespace TurnuvaYonetimi.Controllers
{
    public class TakimController : Controller
    {
        private readonly AppDbContext _db;
        public TakimController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            return View(_db.Takimlar.OrderByDescending(t => t.Puan).ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Takim takim)
        {
            if (ModelState.IsValid)
            {
                _db.Takimlar.Add(takim);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(takim);
        }

        public IActionResult Edit(int id)
        {
            var takim = _db.Takimlar.Find(id);
            return takim == null ? NotFound() : View(takim);
        }

        [HttpPost]
        public IActionResult Edit(Takim takim)
        {
            if (ModelState.IsValid)
            {
                _db.Takimlar.Update(takim);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(takim);
        }

        public IActionResult Delete(int id)
        {
            var takim = _db.Takimlar.Include(t => t.Oyuncular).FirstOrDefault(t => t.Id == id);
            return takim == null ? NotFound() : View(takim);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var takim = _db.Takimlar.Find(id);
            if (takim != null) { _db.Takimlar.Remove(takim); _db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var takim = _db.Takimlar.Include(t => t.Oyuncular).FirstOrDefault(t => t.Id == id);
            return takim == null ? NotFound() : View(takim);
        }
    }
}
