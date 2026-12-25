using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DentalClinicManagement.Data;
using DentalClinicManagement.Models;
using System.Threading.Tasks;

namespace DentalClinicManagement.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public  AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var appointments = _context.Appointments
                .Include(a => a.Dentist)
                .Include(a => a.AppointmentServices)
                    .ThenInclude(aps => aps.Service)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                appointments = appointments.Where(a =>
                    a.PatientName.Contains(searchString) ||
                    a.ContactNumber.Contains(searchString) ||
                    a.AppointmentId.ToString().Contains(searchString));
            }

            var result = await appointments
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            ViewBag.SearchString = searchString;

            return View(result);
        }

        //get appointment edit 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.AppointmentServices)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if(appointment == null)
            {
                return NotFound();
            }

            var model = new AppointmentCreateViewModel
            {
                PatientId = appointment.PatientId,
                PatientName = appointment.PatientName,
                ContactNumber = appointment.ContactNumber,
                DentistId = appointment.DentistId,
                AppointmentDateTime = appointment.AppointmentDateTime,
                DurationMinutes = appointment.DurationMinutes,
                Remarks = appointment.Remarks,
                SelectedServiceIds = appointment.AppointmentServices
                .Select(aps => aps.ServiceId)
                .ToList()
            };

            ViewBag.Dentists = _context.Personnels
                .Where(p => p.Position == "Dentist" && p.IsActive)
                .OrderBy(p => p.FullName)
                .ToList();

            ViewBag.Services = _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToList();

            return View(model);
        }
        // POST Appointments Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AppointmentCreateViewModel model)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.AppointmentServices)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null)
            {
                return NotFound();
            }

            // Prevent editing appointments with final statuses
            if (appointment.Status == "Cancelled" ||
                appointment.Status == "No Show" ||
                appointment.Status == "Completed")
            {
                return BadRequest("This appointment can no longer be edited.");
            }

            // Dentist validation
            var dentist = await _context.Personnels.FirstOrDefaultAsync(p =>
                p.PersonnelId == model.DentistId &&
                p.Position == "Dentist" &&
                p.IsActive);

            if (dentist == null)
            {
                ModelState.AddModelError(
                    "DentistId",
                    "Please select a valid and active dentist.");
            }
            else
            {
                // Check if the dentist is scheduled on the selected day
                string selectedDay = model.AppointmentDateTime.DayOfWeek.ToString();

                bool isScheduled = !string.IsNullOrWhiteSpace(dentist.DutyDays) &&
                    dentist.DutyDays.Split(',')
                        .Select(day => day.Trim())
                        .Contains(selectedDay, StringComparer.OrdinalIgnoreCase);

                if (!isScheduled)
                {
                    ModelState.AddModelError(
                        "DentistId",
                        "The selected dentist is not scheduled on this appointment day.");
                }

                // Check dentist working hours
                if (!dentist.StartTime.HasValue || !dentist.EndTime.HasValue)
                {
                    ModelState.AddModelError(
                        "AppointmentDateTime",
                        "The selected dentist's working hours are not configured.");
                }
                else
                {
                    TimeSpan appointmentStart = model.AppointmentDateTime.TimeOfDay;

                    TimeSpan appointmentEnd = appointmentStart.Add(
                        TimeSpan.FromMinutes(model.DurationMinutes));

                    if (appointmentStart < dentist.StartTime.Value ||
                        appointmentEnd > dentist.EndTime.Value)
                    {
                        ModelState.AddModelError(
                            "AppointmentDateTime",
                            "The appointment must be within the dentist's working hours.");
                    }
                }
            }

            // Service validation
            var selectedServices = model.SelectedServiceIds.Distinct().ToList();

            if (!selectedServices.Any())
            {
                ModelState.AddModelError(
                    "SelectedServiceIds",
                    "Please select at least one dental service.");
            }
            else
            {
                var validServicesCount = await _context.Services.CountAsync(s =>
                    selectedServices.Contains(s.ServiceId) && s.IsActive);

                if (validServicesCount != selectedServices.Count)
                {
                    ModelState.AddModelError(
                        "SelectedServiceIds",
                        "One or more selected services are invalid or inactive.");
                }
            }

            // Appointment date and time validation
            if (model.AppointmentDateTime < DateTime.Now)
            {
                ModelState.AddModelError(
                    "AppointmentDateTime",
                    "Appointment date and time cannot be in the past.");
            }

            // Duration validation
            if (model.DurationMinutes < 1 || model.DurationMinutes > 480)
            {
                ModelState.AddModelError(
                    "DurationMinutes",
                    "Duration must be between 1 and 480 minutes.");
            }
            // Check for overlapping appointments, excluding this one
            if (ModelState.IsValid)
            {
                DateTime newStart = model.AppointmentDateTime;
                DateTime newEnd = newStart.AddMinutes(model.DurationMinutes);

                bool hasConflict = await _context.Appointments.AnyAsync(a =>
                    a.AppointmentId != id &&
                    a.DentistId == model.DentistId &&
                    (a.Status == "Pending" ||
                     a.Status == "Confirmed" ||
                     a.Status == "In Consultation") &&
                    a.AppointmentDateTime < newEnd &&
                    a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > newStart);

                if (hasConflict)
                {
                    ModelState.AddModelError(
                        "AppointmentDateTime",
                        "The selected dentist already has an appointment during this time.");
                }
            }

            // Reload dropdowns if validation fails
            if (!ModelState.IsValid)
            {
                ViewBag.Dentists = await _context.Personnels
                    .Where(p => p.Position == "Dentist" && p.IsActive)
                    .OrderBy(p => p.FullName)
                    .ToListAsync();

                ViewBag.Services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .ToListAsync();

                return View(model);
            }

            // Update appointment information
            appointment.PatientName = model.PatientName;
            appointment.ContactNumber = model.ContactNumber;
            appointment.DentistId = model.DentistId;
            appointment.AppointmentDateTime = model.AppointmentDateTime;
            appointment.DurationMinutes = model.DurationMinutes;
            appointment.Remarks = model.Remarks;

            // Update selected services
            _context.AppointmentService.RemoveRange(appointment.AppointmentServices);

            foreach (var serviceId in selectedServices)
            {
                appointment.AppointmentServices.Add(new AppointmentService
                {
                    ServiceId = serviceId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        //get appointment
        public IActionResult Create()
        {
            ViewBag.Dentists = _context.Personnels
                .Where(p => p.Position == "Dentist" && p.IsActive)
                .OrderBy(p => p.FullName)
                .ToList();

            ViewBag.Services = _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToList();

            return View();
        }
        //Create appointment

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentCreateViewModel model)
        {
            // Dentist validation
            var dentist = await _context.Personnels.FirstOrDefaultAsync(p =>
                p.PersonnelId == model.DentistId &&
                p.Position == "Dentist" &&
                p.IsActive);

            if (dentist == null)
            {
                ModelState.AddModelError(
                    "DentistId",
                    "Please select a valid and active dentist.");
            }
            else
            {
                // Check if the dentist is scheduled on the selected appointment day
                string selectedDay = model.AppointmentDateTime.DayOfWeek.ToString();

                bool isScheduled = !string.IsNullOrWhiteSpace(dentist.DutyDays) &&
                    dentist.DutyDays.Split(',')
                        .Select(day => day.Trim())
                        .Contains(selectedDay, StringComparer.OrdinalIgnoreCase);

                if (!isScheduled)
                {
                    ModelState.AddModelError(
                        "DentistId",
                        "The selected dentist is not scheduled on this appointment day.");
                }
                // Check dentist working hours
                if (!dentist.StartTime.HasValue || !dentist.EndTime.HasValue)
                {
                    ModelState.AddModelError(
                        "AppointmentDateTime",
                        "The selected dentist's working hours are not configured.");
                }
                else
                {
                    TimeSpan appointmentStart = model.AppointmentDateTime.TimeOfDay;

                    TimeSpan appointmentEnd = appointmentStart.Add(
                        TimeSpan.FromMinutes(model.DurationMinutes));

                    if (appointmentStart < dentist.StartTime.Value ||
                        appointmentEnd > dentist.EndTime.Value)
                    {
                        ModelState.AddModelError(
                            "AppointmentDateTime",
                            "The appointment must be within the dentist's working hours.");
                    }
                }
            }

            //service validation
            var selectedServices = model.SelectedServiceIds.Distinct().ToList();

            if (!selectedServices.Any())
            {
                ModelState.AddModelError("SelectedServiceIds", "Please select at least one dental service.");
            }
            else
            {
                var validServicesCount = await _context.Services
                    .CountAsync(s => selectedServices.Contains(s.ServiceId) && s.IsActive);

                if (validServicesCount != selectedServices.Count)
                {
                    ModelState.AddModelError("SelectedServiceIds", "One or more selected services are invalid or inactive.");
                }
            }
            // Appointment date and time validation
            if (model.AppointmentDateTime < DateTime.Now)
            {
                ModelState.AddModelError(
                    "AppointmentDateTime",
                    "Appointment date and time cannot be in the past.");
            }

            if (model.DurationMinutes < 1 || model.DurationMinutes > 480)
            {
                ModelState.AddModelError(
                    "DurationMinutes",
                    "Duration must be between 1 and 480 minutes.");
            }
            // Check for overlapping appointments
            if (dentist != null &&
                model.DurationMinutes >= 1 &&
                model.DurationMinutes <= 480 &&
                ModelState.IsValid)
            {
                DateTime newStart = model.AppointmentDateTime;
                DateTime newEnd = newStart.AddMinutes(model.DurationMinutes);

                bool hasConflict = await _context.Appointments.AnyAsync(a =>
                    a.DentistId == model.DentistId &&
                    (a.Status == "Pending" ||
                     a.Status == "Confirmed" ||
                     a.Status == "In Consultation") &&
                    a.AppointmentDateTime < newEnd &&
                    a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > newStart);

                if (hasConflict)
                {
                    ModelState.AddModelError(
                        "AppointmentDateTime",
                        "The selected dentist already has an appointment during this time.");
                }
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Dentists = await _context.Personnels
                    .Where(p => p.Position == "Dentist" && p.IsActive)
                    .OrderBy(p => p.FullName)
                    .ToListAsync();

                ViewBag.Services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.ServiceName)
                    .ToListAsync();

                return View(model);
            }

            var appointment = new Appointment
            {
                PatientId = model.PatientId,
                PatientName = model.PatientName,
                ContactNumber = model.ContactNumber,
                DentistId = model.DentistId,
                AppointmentDateTime = model.AppointmentDateTime,
                DurationMinutes = model.DurationMinutes,
                DateCreated = DateTime.Now,
                Status = "Pending",
                Remarks = model.Remarks
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            foreach (var serviceId in model.SelectedServiceIds.Distinct())
            {
                var appointmentService = new AppointmentService
                {
                    AppointmentId = appointment.AppointmentId,
                    ServiceId = serviceId
                };

                _context.AppointmentService.Add(appointmentService);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        //get appointment details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments
                .Include(a => a.Dentist)
                .Include(a => a.AppointmentServices)
                    .ThenInclude(aps => aps.Service)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null) 
            { 
                return NotFound();
            }

            return View(appointment);
        }

        //get dentist based on appointment day
        [HttpGet]
        public async Task<IActionResult> GetDentistsByDay(DateTime? appointmentDate)
        {
            if (!appointmentDate.HasValue)
            {
                return Json(new List<object>());
            }
            string selectedDay = appointmentDate.Value.DayOfWeek.ToString();

            var dentists = await _context.Personnels.Where(p => 
                p.Position == "Dentist" && p.IsActive).ToListAsync();

            var availableDentists = dentists
                .Where(p => !string.IsNullOrWhiteSpace(p.DutyDays) &&
                        p.DutyDays.Split(',')
                        .Select(day => day.Trim())
                        .Contains(selectedDay, StringComparer.OrdinalIgnoreCase))
                 .Select(p => new
                 {
                     id = p.PersonnelId,
                     name = p.FullName
                 })
                 .ToList();

            return Json(availableDentists);
        }

        //post appointment confrmation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmArrival(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if(appointment == null)
            {
                return NotFound();
            }

            //only pending appointments can be confirmed
            if (appointment.Status != "Pending")
            {
                return BadRequest("Only Pending appointment can be confirmed.");
            }
            //confirm patient arrival
            appointment.Status = "Confirmed";
            await _context.SaveChangesAsync();

            //redirect to patient management create page
            return RedirectToAction("Create", "Patients",
                   new { appointmentId = appointment.AppointmentId }
                   );
        }
        //Cancel appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var appointment = await _context.Appointments
        .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null)
            {
                return NotFound();
            }

            // Only Pending and Confirmed appointments can be cancelled
            if (appointment.Status != "Pending" &&
                appointment.Status != "Confirmed")
            {
                return BadRequest("This appointment cannot be cancelled.");
            }

            appointment.Status = "Cancelled";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Appointment cancelled successfully!";

            return RedirectToAction(nameof(Index));
        }

        //no show appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNoShow(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null)
            {
                return NotFound();
            }

            if (appointment.Status != "Pending")
            {
                return BadRequest("Only pending appointments can be marked as No Show.");
            }

            if (DateTime.Now < appointment.AppointmentDateTime.AddMinutes(15))
            {
                return BadRequest("The 15-minute grace period has not yet passed.");
            }

            appointment.Status = "No Show";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Appointment marked as No Show successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
