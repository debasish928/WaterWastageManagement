using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore; // <--- ADD THIS LINE
using WaterWastageManagement.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace WaterWastageManagement.Controllers
{
    // Consider renaming this class to 'AlertController' to follow naming conventions
    public class AlertController : Controller
    {
        private readonly ProjectContext _db;

        public AlertController(ProjectContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var meters = _db.TblSmartMeters.Select(m => new {
                Id = m.MeterId,
                Display = m.SerialNumber
            }).ToList();

            ViewBag.MeterId = new SelectList(meters, "Id", "Display");
            return View();
        }

        public async Task<IActionResult> Index()
        {
            // Load the alerts
            var result = await _db.Alert.ToListAsync();

            // Load the meters for the modal dropdown
            var meters = _db.TblSmartMeters.Select(m => new {
                Id = m.MeterId,
                Display = m.SerialNumber
            }).ToList();

            ViewBag.MeterId = new SelectList(meters, "Id", "Display");

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alert alert)
        {
            if (alert.MeterId == 0)
            {
                ModelState.AddModelError("MeterId", "Please select a valid Smart Meter.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    alert.CreatedAt = DateTime.Now;
                    _db.Alert.Add(alert);
                    await _db.SaveChangesAsync();

                    TempData["Message"] = "Alert created successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Database error: " + ex.Message);
                }
            }

            var meters = _db.TblSmartMeters.Select(m => new {
                Id = m.MeterId,
                Display = m.SerialNumber
            }).ToList();

            ViewBag.MeterId = new SelectList(meters, "Id", "Display", alert.MeterId);

            return View(alert);
        }
    }
}