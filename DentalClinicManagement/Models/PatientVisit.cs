using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class PatientVisit
    {
        [Key]
        public int VisitId { get; set; }

        //Ptient
        [Required]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }

        //assigned dentist
        public int? DentistId { get; set; }

        public Personnel? Dentist {get; set; }

        //visit information
        [Required]
        public DateTime ArrivalTime { get; set; } = DateTime.Now;

        [Required]
        public string PriorityLevel { get; set; } = "Normal";

        [Required]
        public string Status { get; set; } = "Waiting";

        [Range(1, 480)]
        public int EstimatedDurationMinutes { get; set; }

        //consultation information
        public DateTime? ConsultationStartTime {  get; set; }
        public DateTime? ConsultationEndTime { get; set; }

        public ICollection<PatientVisitService> PatientVisitServices { get; set; }
         = new List<PatientVisitService>();
    }
}
