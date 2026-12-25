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
        public async Task<IActionResult> Create(int? appointmentId)
        {
            var patient = new Patient();

            if (appointmentId.HasValue)
            {
                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId.Value);

                if (appointment == null)
                {
                    return NotFound();
                }

                // Get basic patient information from the appointment
                patient.FullName = appointment.PatientName;
                patient.ContactNumber = appointment.ContactNumber;

                ViewBag.AppointmentId = appointment.AppointmentId;
            }

            return View(patient);
        }

        //ADD PATIENT

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("PatientId,FullName,Age,Address,ContactNumber")] Patient patient,
    int? appointmentId)
        {
            // Check whether this patient came from an appointment
            Appointment? appointment = null;

            if (appointmentId.HasValue)
            {
                appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId.Value);

                if (appointment == null)
                {
                    return NotFound();
                }

                if (appointment.Status != "Confirmed" || appointment.PatientId.HasValue)
                {
                    return BadRequest("This appointment cannot be registered again.");
                }
            }

            if (ModelState.IsValid)
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                patient.DateRegistered = DateTime.Now;

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                // Link the new patient record to the appointment
                if (appointment != null)
                {
                    appointment.PatientId = patient.PatientId;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Patient registered successfully!";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.AppointmentId = appointmentId;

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
