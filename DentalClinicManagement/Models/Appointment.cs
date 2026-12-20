using System.ComponentModel.DataAnnotations;
namespace DentalClinicManagement.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        //link to permanent patient record
        public int? PatientId { get; set; }

        //aasigned dentist
        [Required]
        public int DentistId { get; set; }

        public Personnel? Dentist { get; set; }

        //basic patient information
        [Required]
        [StringLength(150)]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ContactNumber { get; set; } = string.Empty;

        //Appointment Schedule
        [Required]
        public DateTime AppointmentDateTime { get; set; }

        [Required]
        [Range(1,480)]
        public int DurationMinutes { get; set; }

        public DateTime DateCreated{ get; set; } = DateTime.Now;

        //appintment status
        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, No Show, Completed
        public string? Remarks { get; set; }

        public ICollection<AppointmentService> AppointmentServices { get; set; }
     = new List<AppointmentService>();
    }
}
