using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using WaterWastageManagement.Models;

public class AdminController(ProjectContext _db) : Controller
{
    // --- 1. Dashboard ---
    public async Task<IActionResult> AdminDashBoard()
    {
        // Load all log entries with their linked meter information
        var logList = await _db.WaterConsumptionLog
            .Include(l => l.SmartMeter)
            .ToListAsync();

        // 1. Calculate Total Supplied
        // Prefer explicitly flagged main meters, but fall back to the highest-usage meter
        // so the dashboard still shows a value when no main meter is marked yet.
        var mainMeterIds = logList
            .Where(l => l.SmartMeter != null && l.SmartMeter.IsMainMeter)
            .Select(l => l.MeterId)
            .Distinct()
            .ToList();

        decimal suppliedM3;
        if (mainMeterIds.Count > 0)
        {
            suppliedM3 = logList
                .Where(l => mainMeterIds.Contains(l.MeterId))
                .Sum(l => l.TotalReading_M3);
        }
        else
        {
            var fallbackMeterId = logList
                .GroupBy(l => l.MeterId)
                .OrderByDescending(g => g.Sum(x => x.TotalReading_M3))
                .Select(g => g.Key)
                .FirstOrDefault();

            suppliedM3 = fallbackMeterId == 0
                ? 0m
                : logList.Where(l => l.MeterId == fallbackMeterId).Sum(l => l.TotalReading_M3);
        }

        // 2. Calculate Total Consumed (all remaining meter usage)
        var consumedM3 = logList.Sum(l => l.TotalReading_M3) - suppliedM3;




        var zones = await _db.Zones.ToListAsync();
        var zoneMapItems = await _db.Zones
            .Select(z => new ZoneMapItem
            {
                ZoneName = z.ZoneName,
                Latitude = z.Latitude,
                Longitude = z.Longitude,
                IsActive = z.IsActive,
                UserCount = _db.Property.Count(p => p.Zone == z.ZoneName)
            })
            .ToListAsync();

        var model = new AdminDashboardViewModel
        {
            TotalSupplied = (double)(suppliedM3 * 1000m), // Convert to Liters
            TotalConsumed = (double)(consumedM3 * 1000m), // Convert to Liters
            ActiveLeaks = await _db.Alert.CountAsync(a => !a.IsResolved),
            Zones = zones,
            ZoneMapItems = zoneMapItems,
            RecentMeters = await _db.SmartMeters.Take(5).ToListAsync()
        };

        return View(model);
    }

    // --- 2. Zone & User Management ---
    public async Task<IActionResult> ManageZones() => View(await _db.Zones.ToListAsync());

    public async Task<IActionResult> Index()
    {
        string adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (adminEmail == null)
        {
            TempData["Message"] = "You have to login first";
            return RedirectToAction("Login", "User");
        }
        return View(await _db.TblUser.ToListAsync());
    }

    public async Task<IActionResult> Water() => View(await _db.WaterConsumptionLog.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> ToggleValve(int meterId, string command)
    {
        var meter = await _db.SmartMeters.FindAsync(meterId);
        if (meter != null)
        {
            meter.Status = command == "OFF" ? "Suspended" : "Active";
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }
        return Json(new { success = false });
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> ToggleUserStatus([FromBody] StatusUpdateRequest request)
    {
        var user = await _db.TblUser.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null) return Json(new { success = false });

        user.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        return Json(new { success = true });
    }

    // --- 3. Billing Logic ---
    [HttpPost]
    public async Task<IActionResult> GenerateAndSendBills()
    {
        var tariffRules = await _db.TariffRules.OrderBy(t => t.MinVolume_M3).ToListAsync();
        var allLogs = await _db.WaterConsumptionLog
            .Include(l => l.SmartMeter)
            .Where(l => l.SmartMeter != null)
            .ToListAsync();

        var propertyLookup = await _db.Property
            .Where(p => p.PropertyId != null)
            .ToDictionaryAsync(p => p.PropertyId ?? 0, p => p.Email);

        var billingData = allLogs
            .Where(l => l.SmartMeter != null && l.SmartMeter.PropertyId.HasValue)
            .GroupBy(l => l.SmartMeter.PropertyId!.Value)
            .Select(group => new
            {
                PropertyId = group.Key,
                TotalUsage = group.Sum(l => l.TotalReading_M3),
                UserEmail = propertyLookup.TryGetValue(group.Key, out var email) ? email : string.Empty
            })
            .Where(x => x.TotalUsage > 0 && !string.IsNullOrWhiteSpace(x.UserEmail))
            .ToList();

        string myEmail = "watermanagment5@gmail.com";
        using var client = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(myEmail, "lhqm gaag olxs ejiv")
        };

        int emailsSent = 0;

        foreach (var item in billingData)
        {
            decimal totalBill = CalculateTieredBill(item.TotalUsage, tariffRules);

            try
            {
                string body = $"Hi,<br/><br/>Your total water usage for this billing cycle is {item.TotalUsage:F3} m³. Your calculated bill is: ${totalBill:F2}.";
                using var mail = new MailMessage(myEmail, item.UserEmail, "Monthly Water Bill", body)
                {
                    IsBodyHtml = true
                };
                await client.SendMailAsync(mail);
                emailsSent++;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Email Error: {ex.Message}");
            }
        }

        return Json(new { success = true, message = $"Bills processed. Emails sent: {emailsSent}" });
    }

    // Helper Logic for Tiered Calculation
    private decimal CalculateTieredBill(decimal totalUsage, List<TariffRules> rules)
    {
        if (rules == null || rules.Count == 0)
        {
            return totalUsage * 1.50m;
        }

        decimal bill = 0;
        decimal remainingUsage = totalUsage;

        for (int i = 0; i < rules.Count; i++)
        {
            var rule = rules[i];
            decimal tierStart = rule.MinVolume_M3;
            decimal tierEnd = rule.MaxVolume_M3 ?? decimal.MaxValue;
            decimal tierWidth = Math.Max(0, tierEnd - tierStart);

            decimal usageInThisTier = remainingUsage;
            if (i < rules.Count - 1)
            {
                usageInThisTier = Math.Max(0, Math.Min(remainingUsage, tierWidth));
            }

            bill += usageInThisTier * rule.RatePerCubicMeter;
            remainingUsage -= usageInThisTier;

            if (remainingUsage <= 0) break;
        }

        return bill;
    }

    public class StatusUpdateRequest
    {
        public string Email { get; set; }
        public bool IsActive { get; set; }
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
        catch (Exception ex)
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
        catch (Exception ex)
        {
            TempData["Message"] = "Not Deleted";
        }
        return RedirectToAction("Index");
    }
}