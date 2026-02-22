using Microsoft.AspNetCore.Mvc;
using Flight.Models;
using System.Linq;
using System.Collections.Generic;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext _context;

        public FlightController(FlightContext context)
        {
            _context = context;
        }

        // GET: Flight
        public IActionResult Index()
        {
            var flights = _context.Flights.ToList();
            return View(flights);
        }

        // Details method has been completely removed!

        // GET: Flight/Create
        public IActionResult Create()
        {
            ViewBag.Cities = GetCities();
            return View("AddEdit");
        }

        // POST: Flight/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Flight.Models.Flight flight)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flight);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Cities = GetCities();
            return View("AddEdit", flight);
        }

        // GET: Flight/Edit/5
        public IActionResult Edit(int? id, string? slug)
        {
            if (id == null) return NotFound();

            var flight = _context.Flights.Find(id);
            if (flight == null) return NotFound();

            ViewBag.Cities = GetCities();
            return View("AddEdit", flight);
        }

        // POST: Flight/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Flight.Models.Flight flight)
        {
            if (id != flight.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(flight);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Cities = GetCities();
            return View("AddEdit", flight);
        }

        // GET: Flight/Delete/5
        public IActionResult Delete(int? id, string? slug)
        {
            if (id == null) return NotFound();

            var flight = _context.Flights.FirstOrDefault(m => m.Id == id);
            if (flight == null) return NotFound();

            return View(flight);
        }

        // POST: Flight/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var flight = _context.Flights.Find(id);
            if (flight != null)
            {
                _context.Flights.Remove(flight);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper method to avoid duplicating the city list
        private List<string> GetCities()
        {
            return new List<string>
            {
                "Chicago",
                "Paris",
                "Tokyo",
                "Sydney",
                "Rome",
                "Toronto"
            };
        }
    }
}