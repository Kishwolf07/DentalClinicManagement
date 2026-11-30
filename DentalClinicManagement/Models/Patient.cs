using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; } =string.Empty;

        [Required]
        [StringLength(255)]
        public string Address { get; set; } =string.Empty;

        [Required]
        [StringLength(10)]
        public string Sex { get; set; } =string.Empty;   

        [StringLength(20)]
        public string? ContactNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public DateTime DateRegistered { get; set; } = DateTime.Now;

        public string? MedicalHistory { get; set; }
        public string? DentalHistory { get; set; }
    }
}
