using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class PatientVisitCreateViewModel
    {
        [Required(ErrorMessage ="Please select a patient. ")]
        public int? PatientId { get; set; }

        [Required]
        public string PriorityLevel { get; set; } = "Normal";

        [Required]
        [Range(1, 480, ErrorMessage = "Estimated duration must between 1 and 480 minutes. ")]
        public int EstimatedDurationMinutes { get; set; }

        public List<int> SelectedServiceIds { get; set; } = new List<int>();
    }

}
