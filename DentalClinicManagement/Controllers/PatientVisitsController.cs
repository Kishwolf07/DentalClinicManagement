using DentalClinicManagement.Data;
using DentalClinicManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DentalClinicManagement.Controllers
{
    public class PatientVisitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public PatientVisitsController(ApplicationDbContext context)
        {
            _context = context;
        }
        //retrieve patientvisit record
        public async Task<IActionResult> Index()
        {
            var visits = await _context.PatientVisits
                .Include(pv => pv.Patient)
                .Include(pv => pv.Dentist)
                .OrderBy(pv => pv.Status == "Waiting" ? 0 : 1)
                .ThenBy(pv => pv.PriorityLevel == "Emergency" ? 0: 1) 
                .ThenBy(pv => pv.ArrivalTime)
                .ToListAsync();

            return View(visits);
        }

        //get patientvisits
        public async Task<IActionResult> Create()
        {
            ViewBag.PatientId = new SelectList(
                await _context.Patients
                .OrderBy(p => p.FullName)
                .ToListAsync(),
                "PatientId", "FullName"
                );

            return View(new PatientVisitCreateViewModel());
        }

        // POST: PatientVisits/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientVisitCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PatientId = new SelectList(
                    await _context.Patients
                        .OrderBy(p => p.FullName)
                        .ToListAsync(),
                    "PatientId",
                    "FullName",
                    model.PatientId
                );

                return View(model);
            }

            var patientExists = await _context.Patients
                .AnyAsync(p => p.PatientId == model.PatientId);

            if (!patientExists)
            {
                ModelState.AddModelError("PatientId", "Selected patient does not exist.");

                ViewBag.PatientId = new SelectList(
                    await _context.Patients
                        .OrderBy(p => p.FullName)
                        .ToListAsync(),
                    "PatientId",
                    "FullName",
                    model.PatientId
                );

                return View(model);
            }

            var visit = new PatientVisit
            {
                PatientId = model.PatientId.Value,
                PriorityLevel = model.PriorityLevel,
                EstimatedDurationMinutes = model.EstimatedDurationMinutes,
                ArrivalTime = DateTime.Now,
                Status = "Waiting",
                DentistId = null
            };

            _context.PatientVisits.Add(visit);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Walk-in visit successfully registered.";

            return RedirectToAction(nameof(Index));
        }

        //post patientvisit assign emergency
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignEmergency(int id)
        {
            var visit = await _context.PatientVisits
                .FirstOrDefaultAsync(pv => pv.VisitId == id);

            if(visit == null)
            {
                return NotFound();
            }

            if (visit.Status != "Waiting")
            {
                TempData["ErrorMessage"] = "Priority can only be changed for waiting patients.";
                return RedirectToAction(nameof(Index));
            }

            visit.PriorityLevel = "Emergency";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patient priority successfully changed to Emergency.";
            return RedirectToAction(nameof(Index));

        }
    }
}
