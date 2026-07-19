using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterWastageManagement.Models;

namespace WaterWastageManagement.Controllers
{
    public class PropertyController : Controller
    {
        ProjectContext _db;
        public PropertyController(ProjectContext db)
        {

            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            var result = await _db.Property.ToListAsync();
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Property obj)
        {
            // 1. Check if the email already exists in the database
            bool emailExists = await _db.Property.AnyAsync(p => p.Email == obj.Email);

            if (emailExists)
            {
                // Add a message to the ModelState so the view can display it
                ModelState.AddModelError("Email", "A property is already registered with this email address.");
                return View(obj); // Return the view so the user can fix the input
            }

            try
            {
                await _db.Property.AddAsync(obj);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Property Created Successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Message"] = "An error occurred while creating the property.";
                return View(obj);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var property = await _db.Property.FirstOrDefaultAsync(p => p.PropertyId == id);
            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Property obj)
        {
            var existingProperty = await _db.Property.FirstOrDefaultAsync(p => p.PropertyId == obj.PropertyId);
            if (existingProperty == null)
            {
                return NotFound();
            }

            bool emailExists = await _db.Property.AnyAsync(p => p.Email == obj.Email && p.PropertyId != obj.PropertyId);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "A property is already registered with this email address.");
                return View(existingProperty);
            }

            try
            {
                existingProperty.Email = obj.Email;
                existingProperty.Address = obj.Address;
                existingProperty.Zone = obj.Zone;
                existingProperty.PropertyType = obj.PropertyType;

                _db.Property.Update(existingProperty);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Property Updated Successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Property Not Updated";
                return View(existingProperty);
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            var result = await _db.Property.Where(a => a.PropertyId == id).FirstOrDefaultAsync();
            return View(result);
        }
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var row = await _db.Property.Where(a => a.PropertyId == id).FirstOrDefaultAsync();
                _db.Property.Remove(row);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Deleted Property";
            }
            catch(Exception ex)
            {
                TempData["Message"] = "not Deleted";
            }
            return RedirectToAction("Index");
        }
      

    }
}
