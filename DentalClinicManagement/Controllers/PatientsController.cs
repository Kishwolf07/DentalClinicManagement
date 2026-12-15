using Microsoft.AspNetCore.Mvc;
using DentalClinicManagement.Data;
using DentalClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace DentalClinicManagement.Controllers
{
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }
        //PATIENT LIST AND SEARCH FUNCTIONALITY
        [HttpGet]
        public async Task<IActionResult> Index(string? searchString)
        {
            var patients = _context.Patients.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                if(int.TryParse(searchString, out int patientId))
                {
                    patients = patients.Where(p => p.PatientId == patientId);
                }
                else
                {
                    patients = patients.Where(p => p.FullName.Contains(searchString));
                }
            }

            ViewData["CurrentFilter"] = searchString;
            return View(await patients.OrderBy(p => p.FullName).ToListAsync());
        }

        //PATIENT DETAILS
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _context.Patients
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //ADD PATIENT

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,FullName,Age,Address,ContactNumber")] Patient patient)
        {
            
            if (ModelState.IsValid)
            {
                patient.DateRegistered = DateTime.Now;
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Patient registered successfully!";

                return RedirectToAction(nameof(Index));
            }
            return View(patient);
            
        }

        //EDIT PATIENT FORM

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
                return View(patient);                   
        }

        //UPDATE PATIENT RECORD

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
        [Bind("PatientId,FullName,Age,Address,ContactNumber")] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return BadRequest();
            }
           
            if (!ModelState.IsValid)
            {
                return View(patient);
            }
            var existingPatient = await _context.Patients.FindAsync(id);
            if (existingPatient == null)
            {
                return NotFound();
            }

            existingPatient.FullName = patient.FullName;
            existingPatient.Address = patient.Address;
            existingPatient.Age = patient.Age;
            existingPatient.ContactNumber = patient.ContactNumber;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Patient updated successfully!";
            return RedirectToAction(nameof(Index));
        }

    }
}
