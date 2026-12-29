
using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class PatientVisitService
    {
        [Key]
        public int PatientVisitServiceId { get; set; }

        public int VisitId { get; set; }

        public PatientVisit? PatientVisit { get; set; }

        public int ServiceId { get; set; }

        public Service? Service { get; set; }
    }
}
