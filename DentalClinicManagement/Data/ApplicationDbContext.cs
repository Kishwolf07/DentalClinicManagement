using Microsoft.EntityFrameworkCore;
using DentalClinicManagement.Models;

namespace DentalClinicManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Personnel> Personnels { get; set; }

        //Appointment Management
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentService> AppointmentService { get; set; }
        public DbSet<PatientVisit> PatientVisits { get; set; }
        public DbSet<PatientVisitService> PatientVisitServices { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Appointment - Patient (Optional relationship)
            modelBuilder.Entity<Appointment>()
                .HasOne<Patient>()
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment - Dentist (Personnel)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Dentist)
                .WithMany()
                .HasForeignKey(a => a.DentistId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppointmentService - Appointment
            modelBuilder.Entity<AppointmentService>()
                .HasOne(aps => aps.Appointment)
                .WithMany(a => a.AppointmentServices)
                .HasForeignKey(aps => aps.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // AppointmentService - Service
            modelBuilder.Entity<AppointmentService>()
                .HasOne(aps => aps.Service)
                .WithMany()
                .HasForeignKey(aps => aps.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            //PatientVisit - patient
            modelBuilder.Entity<PatientVisit>()
                .HasOne(pv => pv.Patient)
                .WithMany()
                .HasForeignKey(PV => PV.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            //PatientVisit - Dentist
            modelBuilder.Entity<PatientVisit>()
                .HasOne(pv => pv.Dentist)
                .WithMany()
                .HasForeignKey(pv => pv.DentistId)
                .OnDelete(DeleteBehavior.Restrict);

            // PatientVisitService - PatientVisit

            modelBuilder.Entity<PatientVisitService>()
                .HasOne(pvs => pvs.PatientVisit)
                .WithMany(pv => pv.PatientVisitServices)
                .HasForeignKey(pvs => pvs.VisitId)
                .OnDelete(DeleteBehavior.Cascade);

            // PatientVisitService - Service

            modelBuilder.Entity<PatientVisitService>()
                .HasOne(pvs => pvs.Service)
                .WithMany()
                .HasForeignKey(pvs => pvs.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
