using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DentalClinicManagement.Data;
using DentalClinicManagement.Models;

namespace DentalClinicManagement.Controllers
{
    public class PersonnelsController : Controller
    {
        private readonly ApplicationDbContext _context;
        // databas context
        public PersonnelsController(ApplicationDbContext context)
        {
            _context = context;
        }
        //display and search personnel
        [HttpGet]
        public async Task<IActionResult> Index(string searchString, bool showInactive = false)
        {
            var personnels = _context.Personnels
                .AsNoTracking()
                .Where(p => p.IsActive != showInactive);

            if (!string.IsNullOrEmpty(searchString))
            {
               personnels = personnels.Where(p =>
               p.PersonnelId.ToString().Contains(searchString) ||
               p.FullName.Contains(searchString));
            }

            var result = await personnels
                .OrderBy(p => p.FullName)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.ShowInactive = showInactive;

            return View(result);
        }

        //display add personnel form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //save personnel record

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Personnel personnel)
        {
            if (ModelState.IsValid)
            {
                personnel.DateRegistered = DateTime.Now;
                personnel.IsActive = true;

                // Assign default work schedule for Secretary
                if (personnel.Position == "Secretary")
                {
                    personnel.DutyDays = "Monday, Tuesday, Wednesday, Thursday, Friday, Saturday";
                    personnel.StartTime = new TimeSpan(8, 0, 0);
                    personnel.EndTime = new TimeSpan(17, 0, 0);
                }

                _context.Personnels.Add(personnel);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Personnel added successfully!";

                return RedirectToAction(nameof(Index));
            }

            return View(personnel);
        }

        //display personnel details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personnel = await _context.Personnels
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PersonnelId == id);

            if(personnel == null)
            {
                return NotFound();
            }
            return View(personnel);
        }

        //display edit form
        [HttpGet]
        public async Task <IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var personnel = await _context.Personnels.FindAsync(id);

            if(personnel == null || !personnel.IsActive)
            {
                return NotFound();
            }
            return View(personnel);
        }

        //update personnel record
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Personnel personnel)
        {
            if (id != personnel.PersonnelId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingPersonnel = await _context.Personnels.FindAsync(id);

                if (existingPersonnel == null || !existingPersonnel.IsActive)
                {
                    return NotFound();
                }

                existingPersonnel.FullName = personnel.FullName;
                existingPersonnel.ContactNumber = personnel.ContactNumber;
                existingPersonnel.Address = personnel.Address;
                existingPersonnel.Position = personnel.Position;

                //Update dentist duty schedule
                if (personnel.Position == "Dentist")
                {
                    existingPersonnel.DutyDays = personnel.DutyDays;
                    existingPersonnel.StartTime = personnel.StartTime;
                    existingPersonnel.EndTime = personnel.EndTime;
                }
                else if (personnel.Position == "Secretary")
                {
                    existingPersonnel.DutyDays = "Monday, Tuesday, Wednesday, Thursday, Friday, Saturday";
                    existingPersonnel.StartTime = new TimeSpan(8, 0, 0);
                    existingPersonnel.EndTime = new TimeSpan(17, 0, 0);
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Personnel updated successfully!";

                return RedirectToAction(nameof(Index));
            }

            return View(personnel);
        }

        //deactivate personnel record
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var personnel = await _context.Personnels.FindAsync(id);
            if (personnel == null || !personnel.IsActive)
            {
                return NotFound();
            }
            personnel.IsActive = false;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Personnel deactivated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var personnel = await _context.Personnels.FindAsync(id);
            if (personnel == null || personnel.IsActive)
            {
                return NotFound();
            }
            personnel.IsActive = true;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Personnel restored successfully!";
            return RedirectToAction(nameof(Index));
        }
        
    }

}
