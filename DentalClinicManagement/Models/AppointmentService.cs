
using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class AppointmentService
    {
        [Key]
        public int AppointmentServiceId { get; set; }

        // Related appointment
        [Required]
        public int AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }

        // Selected dental service
        [Required]
        public int ServiceId { get; set; }

        public Service? Service { get; set; }
    }
}
