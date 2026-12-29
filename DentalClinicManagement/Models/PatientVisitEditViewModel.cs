
using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class PatientVisitEditViewModel
    {
        public int VisitId { get; set; }

        [Required]
        public string PriorityLevel { get; set; } = "Normal";

        [Range(1, 480)]
        public int EstimatedDurationMinutes { get; set; }

        public List<int> SelectedServiceIds { get; set; } = new();
    }
}
