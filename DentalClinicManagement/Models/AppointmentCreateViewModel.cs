
using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class AppointmentCreateViewModel
    {
        public int? PatientId { get; set; }

        [Required(ErrorMessage = "Patient name is required.")]
        [StringLength(150)]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(20)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a dentist.")]
        public int DentistId { get; set; }

        [Required(ErrorMessage = "Appointment date and time are required.")]
        public DateTime AppointmentDateTime { get; set; }

        [Required]
        [Range(1, 480, ErrorMessage = "Duration must be between 1 and 480 minutes.")]
        public int DurationMinutes { get; set; }

        public List<int> SelectedServiceIds { get; set; } = new List<int>();

        public string? Remarks { get; set; }
    }
}
