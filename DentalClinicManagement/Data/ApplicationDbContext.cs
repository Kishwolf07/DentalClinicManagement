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

    }
}
