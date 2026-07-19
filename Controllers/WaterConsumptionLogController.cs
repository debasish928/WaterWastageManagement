using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WaterWastageManagement.Models;

namespace WaterWastageManagement.Controllers
{
    public class WaterConsumptionLogController : Controller
    {
        ProjectContext _db;
        public WaterConsumptionLogController(ProjectContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            var result = await _db.WaterConsumptionLog.ToListAsync();
            // Current Logic
            var totalSuppliedM3 = await _db.WaterConsumptionLog.SumAsync(l => (decimal)l.TotalReading_M3);
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            // Fetch real data from the database
            var meters = _db.TblSmartMeters.Select(m => new {
                Id = m.MeterId,
                Display = m.SerialNumber // What the user sees
            }).ToList();

            // Pass the REAL IDs to the dropdown
            ViewBag.Meters = new SelectList(meters, "Id", "Display");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(WaterConsumptionLog obj)
        {
            try
            {
                await _db.WaterConsumptionLog.AddAsync(obj);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Inserted";
            }
            catch(Exception ex)
            {
                TempData["Message"] = "NotInserted";
            }
            return RedirectToAction("Index");
        }
        // GET: WaterConsumptionLog/Edit/5
        // 1. GET: Fetches the data to display in the Edit form
        // THIS MUST EXIST to open the page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var meters = _db.TblSmartMeters.Select(m => new {
                Id = m.MeterId,
                Display = m.SerialNumber // What the user sees
            }).ToList();

            // Pass the REAL IDs to the dropdown
            ViewBag.Meters = new SelectList(meters, "Id", "Display");
            var rew = await _db.WaterConsumptionLog.Where(a => a.LogId == id).FirstOrDefaultAsync();
            return View(rew);
        }

        // 2. POST: Saves the edited data to the database
        [HttpPost]
      
        public async Task<IActionResult> Edit(WaterConsumptionLog obj)
        {
            try
            {
                 _db.WaterConsumptionLog.Update(obj);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Inserted";
            }
            catch (Exception ex)
            {
                TempData["Message"] = "NotInserted";
            }
            return RedirectToAction("Index");
        }
        // IMPORTANT: If validation fails, we must re-populate the ViewBag 
        // or the dropdown will be empty when the page reloads.
       
        
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var row = await _db.WaterConsumptionLog.Where(a => a.LogId == id).FirstOrDefaultAsync();
                _db.WaterConsumptionLog.Remove(row);
                await _db.SaveChangesAsync();
                TempData["Message"] = " Deleted";
            }
            catch(Exception ex)
            {
                TempData["Message"] = "Not Deleted";
            }
            return RedirectToAction("Index");
        }
    }
}
