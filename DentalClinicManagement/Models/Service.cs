using System.ComponentModel.DataAnnotations;

namespace DentalClinicManagement.Models
{
    public class Service
    {
        [Key]
        public int ServiceId { get; set; }

        [Required]
        [StringLength(150)]
        public string ServiceName { get; set; } = string.Empty;
        [Required]
        public int ServiceCost { get; set; }

        public string ServiceDescription { get; set; }
    }
}

