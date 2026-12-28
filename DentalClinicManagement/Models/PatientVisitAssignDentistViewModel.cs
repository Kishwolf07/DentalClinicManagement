using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class PatientVisitAssignDentistViewModel
    {
        public int VisitId { get; set; }

        [Required(ErrorMessage = "Please select a dentist. ")]
        public int? Dentistid { get; set; }
    }
}
