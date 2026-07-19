using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WaterWastageManagement.Models;

namespace WaterWastageManagement.Controllers
{
    public class SmartMetersController : Controller
    {
        ProjectContext _db;
        public SmartMetersController(ProjectContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            var result =await  _db.TblSmartMeters.ToListAsync();
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            // Important: Pass the properties to the view for the dropdown
            ViewBag.Properties = new SelectList(_db.Property, "PropertyId", "Address");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(SmartMeters obj)
        {
            try
            {
                await _db.TblSmartMeters.AddAsync(obj);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Insert SmartMeter";
            }
            catch(Exception ex)
            {
                TempData["Message"] = "Insert Faliur";
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var smartMeter = await _db.TblSmartMeters.FindAsync(id);
            if (smartMeter == null) return NotFound();

            // Load properties, pre-selecting the current PropertyId
            ViewBag.Properties = new SelectList(_db.Property, "PropertyId", "Address", smartMeter.PropertyId);

            return View(smartMeter);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Good security practice
        public async Task<IActionResult> Edit(int id, SmartMeters obj)
        {
            // 1. Verify the ID
            if (id != obj.MeterId) return NotFound();

            // 2. Check if the input is valid (e.g., fields not empty)
            if (ModelState.IsValid)
            {
                try
                {
                    _db.TblSmartMeters.Update(obj);
                    await _db.SaveChangesAsync();
                    TempData["Message"] = "Updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Unable to save changes. Try again.");
                }
            }

            // 3. IMPORTANT: If we reached here, validation failed. 
            // We MUST re-populate the ViewBag or the dropdown will be empty!
            ViewBag.Properties = new SelectList(_db.Property, "PropertyId", "Address", obj.PropertyId);

            return View(obj);
        }
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var row = await _db.TblSmartMeters.Where(a => a.MeterId == id).FirstOrDefaultAsync();
                _db.TblSmartMeters.Remove(row);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Deleted";
            }
            catch(Exception ex)
            {
                TempData["Message"] = "Not Deleted";
            }
            return RedirectToAction("Index");
        }

    }
}

