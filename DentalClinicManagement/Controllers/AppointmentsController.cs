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
        public async Task<IActionResult> Index()
        {
           var appointments = await _context.Appointments
             .Include(a => a.Dentist)
             .Include(a => a.AppointmentServices)
             .ThenInclude(aps => aps.Service)
             .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

            return View(appointments);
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
            //dentist validation
            var dentistExist = await _context.Personnels.AnyAsync(p =>
                p.PersonnelId == model.DentistId &&
                p.Position == "Dentist" &&
                p.IsActive);

            if (!dentistExist)
            {
                ModelState.AddModelError("DentistId", "Please select a valid and active dentist. ");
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
    }
}
