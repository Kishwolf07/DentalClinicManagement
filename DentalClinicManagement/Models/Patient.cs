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
        public int Age { get; set; }

        [StringLength(20)]
        public string? ContactNumber { get; set; }
        public DateTime DateRegistered { get; set; } = DateTime.Now;

        internal int ToString(object age)
        {
            throw new NotImplementedException();
        }
    }
}
