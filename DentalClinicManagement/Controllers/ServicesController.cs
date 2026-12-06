using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DentalClinicManagement.Data;
using DentalClinicManagement.Models;

namespace DentalClinicManagement.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string searchString, bool showInactive = false)
        {
            var services = _context.Services.AsNoTracking()
                .Where(s => showInactive ? !s.IsActive : s.IsActive);

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                if (int.TryParse(searchString, out int serviceId))
                {
                    services = services.Where(s => s.ServiceId == serviceId || 
                    s.ServiceName.Contains(searchString));
                }
                else
                {
                    services = services.Where(s => s.ServiceName.Contains(searchString));
                }
            }
            var serviceList = await services
                .OrderBy(s => s.ServiceName).
                ToListAsync();

           

            ViewBag.SearchString = searchString; // Preserve the search string in the view
            ViewBag.ShowInactive = showInactive; // Preserve the showInactive state in the view

            return View(serviceList);
        }

        //View Service Details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var service = await _context.Services
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.ServiceId == id);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }
        //Display add service form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //save new service to database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service service)
        {
            if (ModelState.IsValid)
            {
                service.IsActive = true; // Set the service as active by default
                _context.Add(service);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service added successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        //Display Updated Service form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if(service == null)
            {
                return NotFound();
            }
            return View(service);
        }

        //Save updated service
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("ServiceId,ServiceName,ServiceCost,ServiceDescription")] Service service)
        {
            if (id != service.ServiceId)
            {
                return BadRequest();

            }
            if (!ModelState.IsValid)
            {
                return View(service);
            }
            var existingService = await _context.Services.FindAsync(id);
            if(existingService == null)
            {
                return NotFound();
            }

            existingService.ServiceName = service.ServiceName;
            existingService.ServiceCost = service.ServiceCost;
            existingService.ServiceDescription = service.ServiceDescription;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Service updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            service.IsActive = false;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Service deactivated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            service.IsActive = true;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Service restored successfully!";
            return RedirectToAction(nameof(Index));
        }

    }
}
