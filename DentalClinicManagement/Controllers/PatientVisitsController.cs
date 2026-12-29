using DentalClinicManagement.Data;
using DentalClinicManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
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
        public async Task<IActionResult> Index(string? searchString)
        {
            var visitsQuery = _context.PatientVisits
                .Include(pv => pv.Patient)
                .Include(pv => pv.Dentist)
                .Include(pv => pv.PatientVisitServices)
                    .ThenInclude(pvs => pvs.Service)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                visitsQuery = visitsQuery.Where(pv =>
                    pv.Patient != null &&
                    pv.Patient.FullName.Contains(searchString));
            }

            var visits = await visitsQuery
                .OrderBy(pv => pv.Status == "Waiting" ? 0 : 1)
                .ThenBy(pv => pv.PriorityLevel == "Emergency" ? 0 : 1)
                .ThenBy(pv => pv.ArrivalTime)
                .ToListAsync();

            ViewBag.Dentists = await _context.Personnels
                .Where(p => p.IsActive && p.Position == "Dentist")
                .OrderBy(p => p.FullName)
                .ToListAsync();

            ViewBag.SearchString = searchString;

            return View(visits);
        }

        //get patientvisits
        public async Task<IActionResult> Create()
        {
            ViewBag.PatientId = new SelectList(
                 _context.Patients.OrderBy(p => p.FullName),
                 "PatientId",
                 "FullName"
                );

            ViewBag.Services = await _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToListAsync();

            return View();
        }

        // POST: PatientVisits/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientVisitCreateViewModel model)
        {
            // Validate selected dental services
            var selectedServiceIds = model.SelectedServiceIds?
                .Distinct()
                .ToList() ?? new List<int>();

            if (!selectedServiceIds.Any())
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please select at least one dental service."
                );
            }
            else
            {
                var activeServiceIds = await _context.Services
                    .Where(s => s.IsActive && selectedServiceIds.Contains(s.ServiceId))
                    .Select(s => s.ServiceId)
                    .ToListAsync();

                if (activeServiceIds.Count != selectedServiceIds.Count)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "One or more selected dental services are invalid or inactive."
                    );
                }
            }

            // Reload form data if validation fails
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

                ViewBag.Services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .ToListAsync();

                return View(model);
            }

            // Validate patient
            var patientExists = await _context.Patients
                .AnyAsync(p => p.PatientId == model.PatientId);

            if (!patientExists)
            {
                ModelState.AddModelError(
                    "PatientId",
                    "Selected patient does not exist."
                );

                ViewBag.PatientId = new SelectList(
                    await _context.Patients
                        .OrderBy(p => p.FullName)
                        .ToListAsync(),
                    "PatientId",
                    "FullName",
                    model.PatientId
                );

                ViewBag.Services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .ToListAsync();

                return View(model);
            }

            // Prevent walk-in registration if patient has an active appointment today
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var hasActiveAppointment = await _context.Appointments
                .AnyAsync(a =>
                    a.PatientId == model.PatientId &&
                    (a.Status == "Pending" ||
                     a.Status == "Confirmed" ||
                     a.Status == "In Consultation"));

            if (hasActiveAppointment)
            {
                ModelState.AddModelError(
                    "PatientId",
                    "This patient already has an active appointment. Please check Appointment Management.");

                ViewBag.PatientId = new SelectList(
                    await _context.Patients
                        .OrderBy(p => p.FullName)
                        .ToListAsync(),
                    "PatientId",
                    "FullName",
                    model.PatientId
                );

                ViewBag.Services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .ToListAsync();

                return View(model);
            }

            // Prevent duplicate active walk-in visits
            var hasActiveVisit = await _context.PatientVisits
                .AnyAsync(pv =>
                    pv.PatientId == model.PatientId &&
                    (pv.Status == "Waiting" ||
                     pv.Status == "In Consultation"));

            if (hasActiveVisit)
            {
                ModelState.AddModelError(
                    "PatientId",
                    "This patient already has an active walk-in visit."
                );

                ViewBag.PatientId = new SelectList(
                    await _context.Patients
                        .OrderBy(p => p.FullName)
                        .ToListAsync(),
                    "PatientId",
                    "FullName",
                    model.PatientId
                );

                ViewBag.Services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .ToListAsync();

                return View(model);
            }

            // Create walk-in visit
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

            // Save selected dental services
            var visitServices = selectedServiceIds.Select(serviceId =>
                new PatientVisitService
                {
                    VisitId = visit.VisitId,
                    ServiceId = serviceId
                }
            ).ToList();

            _context.PatientVisitServices.AddRange(visitServices);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Walk-in visit successfully registered.";

            return RedirectToAction(nameof(Index));
        }

        // GET: PatientVisits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visit = await _context.PatientVisits
                .Include(pv => pv.PatientVisitServices)
                .FirstOrDefaultAsync(pv => pv.VisitId == id);

            if (visit == null)
            {
                return NotFound();
            }

            // Only waiting visits can be edited
            if (visit.Status != "Waiting")
            {
                TempData["ErrorMessage"] =
                    "Only waiting walk-in visits can be edited.";

                return RedirectToAction(nameof(Index));
            }

            var model = new PatientVisitEditViewModel
            {
                VisitId = visit.VisitId,
                PriorityLevel = visit.PriorityLevel,
                EstimatedDurationMinutes = visit.EstimatedDurationMinutes,
                SelectedServiceIds = visit.PatientVisitServices
                    .Select(pvs => pvs.ServiceId)
                    .ToList()
            };

            ViewBag.Services = await _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToListAsync();

            return View(model);
        }

        // POST: PatientVisits/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PatientVisitEditViewModel model)
        {
            var visit = await _context.PatientVisits
                .Include(pv => pv.PatientVisitServices)
                .FirstOrDefaultAsync(pv => pv.VisitId == model.VisitId);

            if (visit == null)
            {
                return NotFound();
            }

            // Only waiting visits can be edited
            if (visit.Status != "Waiting")
            {
                TempData["ErrorMessage"] =
                    "Only waiting walk-in visits can be edited.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Services = await _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToListAsync();

            var selectedServiceIds = model.SelectedServiceIds
                .Distinct()
                .ToList();

            // At least one service is required
            if (!selectedServiceIds.Any())
            {
                ModelState.AddModelError(
                    "",
                    "Please select at least one dental service.");
            }
            else
            {
                // Check if all selected services are active and valid
                var activeServiceCount = await _context.Services
                    .CountAsync(s =>
                        s.IsActive &&
                        selectedServiceIds.Contains(s.ServiceId));

                if (activeServiceCount != selectedServiceIds.Count)
                {
                    ModelState.AddModelError(
                        "",
                        "One or more selected services are invalid or inactive.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Update visit information
            visit.PriorityLevel = model.PriorityLevel;
            visit.EstimatedDurationMinutes = model.EstimatedDurationMinutes;

            // Update requested services
            _context.PatientVisitServices.RemoveRange(
                visit.PatientVisitServices);

            foreach (var serviceId in selectedServiceIds)
            {
                _context.PatientVisitServices.Add(
                    new PatientVisitService
                    {
                        VisitId = visit.VisitId,
                        ServiceId = serviceId
                    });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Walk-in visit successfully updated.";

            return RedirectToAction(nameof(Index));
        }

        // GET: PatientVisits/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visit = await _context.PatientVisits
                .Include(pv => pv.Patient)
                .Include(pv => pv.Dentist)
                .Include(pv => pv.PatientVisitServices)
                    .ThenInclude(pvs => pvs.Service)
                .FirstOrDefaultAsync(pv => pv.VisitId == id);

            if (visit == null)
            {
                return NotFound();
            }

            return View(visit);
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
        //tO CANCEL WALK PATIENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelVisit(int id)
        {
            var visit = await _context.PatientVisits.FindAsync(id);

            if (visit == null)
            {
                return NotFound();
            }

            if (visit.Status != "Waiting")
            {
                TempData["ErrorMessage"] = "Only waiting visits can be cancelled.";
                return RedirectToAction(nameof(Index));
            }

            visit.Status = "Cancelled";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Walk-in visit cancelled successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Assign Dentist
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignDentist(
            PatientVisitAssignDentistViewModel model)
        {
            // Find the walk-in visit
            var visit = await _context.PatientVisits
                .FirstOrDefaultAsync(pv => pv.VisitId == model.VisitId);

            if (visit == null)
            {
                return NotFound();
            }

            // Only waiting patients can be assigned
            if (visit.Status != "Waiting")
            {
                TempData["ErrorMessage"] =
                    "Only waiting patients can be assigned a dentist.";

                return RedirectToAction(nameof(Index));
            }

            // Validate the selected dentist
            if (!ModelState.IsValid)
            {
                TempData["AssignDentistError"] =
                    string.Join(" ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));

                TempData["OpenAssignDentistModal"] = model.VisitId;

                return RedirectToAction(nameof(Index));
            }

            var dentist = await _context.Personnels
                .FirstOrDefaultAsync(p =>
                    p.PersonnelId == model.Dentistid &&
                    p.Position == "Dentist" &&
                    p.IsActive);

            if (dentist == null)
            {
                TempData["AssignDentistError"] =
                    "Selected dentist is invalid or inactive.";

                TempData["OpenAssignDentistModal"] = model.VisitId;

                return RedirectToAction(nameof(Index));
            }

            // Check dentist availability
            var proposedStart = DateTime.Now;

            var proposedEnd = proposedStart.AddMinutes(
                visit.EstimatedDurationMinutes);

            // Check scheduled appointments
            var appointments = await _context.Appointments
                .Where(a =>
                    a.DentistId == dentist.PersonnelId &&
                    (a.Status == "Pending" ||
                     a.Status == "Confirmed" ||
                     a.Status == "In Consultation") &&
                    a.AppointmentDateTime < proposedEnd)
                .ToListAsync();

            var appointmentConflict = appointments.Any(a =>
                a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > proposedStart);

            // Check other ongoing walk-in consultations
            var ongoingVisits = await _context.PatientVisits
                .Where(pv =>
                    pv.DentistId == dentist.PersonnelId &&
                    pv.VisitId != visit.VisitId &&
                    pv.Status == "In Consultation" &&
                    pv.ConsultationStartTime != null)
                .ToListAsync();

            var walkInConflict = ongoingVisits.Any(pv =>
            {
                var consultationEnd = pv.ConsultationEndTime ??
                    pv.ConsultationStartTime!.Value.AddMinutes(
                        pv.EstimatedDurationMinutes);

                return pv.ConsultationStartTime < proposedEnd &&
                       consultationEnd > proposedStart;
            });

            // Reject assignment if there is a conflict
            if (appointmentConflict || walkInConflict)
            {
                TempData["AssignDentistError"] =
                    "This dentist is currently unavailable due to an existing appointment or consultation.";

                TempData["OpenAssignDentistModal"] = model.VisitId;

                return RedirectToAction(nameof(Index));
            }

            // Check if dentist already has another waiting walk-in
            var dentistHasWaitingPatient = await _context.PatientVisits
                .AnyAsync(pv =>
                    pv.DentistId == dentist.PersonnelId &&
                    pv.VisitId != visit.VisitId &&
                    pv.Status == "Waiting");

            if (dentistHasWaitingPatient)
            {
                TempData["AssignDentistError"] =
                    "This dentist already has another waiting walk-in patient assigned.";

                TempData["OpenAssignDentistModal"] = model.VisitId;

                return RedirectToAction(nameof(Index));
            }

            // Assign the dentist
            visit.DentistId = dentist.PersonnelId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Dentist successfully assigned to the walk-in patient.";

            return RedirectToAction(nameof(Index));
        }

    }
}
